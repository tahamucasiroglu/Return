#pragma warning disable CS1591
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading.Channels;
using Microsoft.Extensions.Logging;
using Return.Abstract;
using Return.Extensions;

namespace Return.Logging;

/// <summary>
/// [TR] Varsayılan IReturnLogger implementasyonu. Microsoft.Extensions.Logging.ILogger kullanır.
/// Async loglama Channel ile desteklenir. Kalıptaki yer tutucuları tek geçişte doldurur; mesajın içindeki süslü parantezlere dokunmaz.
/// Async kipte zaman, TraceId, SpanId ve Data metni Log çağrısı sırasında alınır; ILogger kapsamlarının tamamı gerekiyorsa
/// EnableAsyncLogging = false kullanın.
/// <para></para>
/// [EN] Default IReturnLogger implementation. Uses Microsoft.Extensions.Logging.ILogger.
/// Async logging supported via Channel. Fills the template placeholders in a single pass; braces inside the message are left alone.
/// In async mode the time, TraceId, SpanId and Data text are captured during the Log call; when you need every ILogger scope,
/// use EnableAsyncLogging = false.
/// </summary>
public class ReturnLogger : IReturnLogger, IDisposable
{
	private const string DefaultTimestampFormat = "yyyy-MM-dd HH:mm:ss.fff";

	// {Ad}, {Ad,hizalama} ve {Ad:biçim}
	private static readonly Regex _placeholder = new(@"\{(\w+)(?:,(-?\d+))?(?::([^}]+))?\}", RegexOptions.Compiled);

	private readonly ILogger _logger;
	private readonly ReturnLoggingOptions _options;
	private readonly Channel<LogEntry>? _channel;
	private readonly Task? _processingTask;
	private bool _disposed;

	private sealed record LogEntry(
		IReturn Result, string? CustomMessage, LogLevel? Level, LogLanguage Language, string Template,
		DateTime Timestamp, string? ActivityTraceId, string? ActivitySpanId, string DataText)
	{
		public string? TraceId => Result.Context?.TraceId ?? ActivityTraceId;
	}

	public ReturnLogger(ILogger logger, ReturnLoggingOptions options)
	{
		_logger = logger;
		_options = options;

		if (options.EnableAsyncLogging)
		{
			_channel = Channel.CreateUnbounded<LogEntry>(new UnboundedChannelOptions
			{
				SingleReader = true,
				SingleWriter = false
			});
			_processingTask = ProcessChannelAsync(_channel.Reader);
		}
	}

	public void Log(IReturn result) => Log(result, null, null, null, null);

	public void Log(IReturn result, string? customMessage, LogLevel? level, LogLanguage? language, string? template)
	{
		var entry = CreateEntry(result, customMessage, level, language ?? _options.Language, template ?? _options.Template);

		if (_options.EnableAsyncLogging && _channel != null)
			_channel.Writer.TryWrite(entry);
		else
			WriteLog(entry);
	}

	// Çağrı anına ait her şey burada alınır; arka plan görevi isteğin Activity'sini göremez ve
	// veriyi istekle aynı anda okumamalıdır.
	private LogEntry CreateEntry(IReturn result, string? customMessage, LogLevel? level, LogLanguage language, string template)
	{
		var activity = Activity.Current is { IdFormat: ActivityIdFormat.W3C } current ? current : null;

		return new LogEntry(
			result, customMessage, level, language, template, DateTime.Now,
			activity?.TraceId.ToHexString(), activity?.SpanId.ToHexString(),
			_options.IncludeData && template.Contains("{Data", StringComparison.Ordinal) ? GetDataText(result) : string.Empty);
	}

	private async Task ProcessChannelAsync(ChannelReader<LogEntry> reader)
	{
		await foreach (var entry in reader.ReadAllAsync().ConfigureAwait(false))
		{
			try
			{
				using (BeginActivityScope(entry))
					WriteLog(entry);
			}
			catch (Exception ex)
			{
				// Tek bir hatalı kayıt döngüyü durdurursa sonraki bütün kayıtlar kaybolur.
				Trace.TraceError("Return.Logging could not write a log entry: {0}", ex);
			}
		}
	}

	private IDisposable? BeginActivityScope(LogEntry entry)
	{
		if (entry.ActivityTraceId is null)
			return null;

		return _logger.BeginScope(new LogValues(
			$"TraceId:{entry.ActivityTraceId}, SpanId:{entry.ActivitySpanId}",
			("TraceId", entry.ActivityTraceId),
			("SpanId", entry.ActivitySpanId)));
	}

	private void WriteLog(LogEntry entry)
	{
		var result = entry.Result;
		var logLevel = entry.Level ?? _options.SeverityToLogLevel(result.Severity);
		if (!_logger.IsEnabled(logLevel))
			return;

		var (text, exception) = Format(entry);

		// Hazır metin tek bir alan olarak gider. Kalıp sabit kaldığı için Serilog ve Seq kayıtları
		// gruplayabilir, ayrıca iletideki süslü parantezler şablon sanılmaz.
		var state = new LogValues(
			text,
			("ReturnMessage", text),
			("ReturnSeverity", result.Severity),
			("ReturnStatus", result.Status),
			("ReturnErrorCode", result.ErrorCode),
			("ReturnTraceId", entry.TraceId),
			("ReturnType", result.GetType().Name),
			("{OriginalFormat}", "{ReturnMessage:l}"));

		_logger.Log(logLevel, default, state, exception, static (s, _) => s.ToString());
	}

	private (string Text, Exception? Exception) Format(LogEntry entry)
	{
		var result = entry.Result;
		var exception = _options.IncludeException ? result.Exception : null;
		var isExceptionInTemplate = false;

		var text = _placeholder.Replace(entry.Template, match =>
		{
			var name = match.Groups[1].Value;
			var format = match.Groups[3];
			if (format.Success && name != "Timestamp")
				return match.Value;

			string? value;
			switch (name)
			{
				case "Timestamp": value = FormatTimestamp(entry.Timestamp, format.Success ? format.Value : DefaultTimestampFormat); break;
				case "Level":
				case "Severity": value = result.Severity.ToString(); break;
				case "Status": value = result.Status.ToString(); break;
				case "Type": value = result.GetType().Name; break;
				case "Message": value = GetMessage(entry); break;
				case "ErrorCode": value = result.ErrorCode?.ToString(CultureInfo.InvariantCulture); break;
				case "TraceId": value = entry.TraceId; break;
				case "Data": value = entry.DataText; break;
				case "Exception":
					isExceptionInTemplate = true;
					value = _options.IncludeStackTrace ? exception?.ToString() : exception?.Message;
					break;
				default: return match.Value;
			}

			return Align(value ?? string.Empty, match.Groups[2]);
		});

		if (exception is null || isExceptionInTemplate)
			return (text, null);

		return _options.IncludeStackTrace
			? (text, exception)
			: ($"{text} | Exception: {exception.GetType().Name}: {exception.Message}", null);
	}

	private static string GetMessage(LogEntry entry) => string.IsNullOrEmpty(entry.CustomMessage)
		? LogMessageProvider.GetMessage(entry.Result, entry.Language)
		: entry.CustomMessage;

	private static string Align(string value, Group alignment)
	{
		if (!alignment.Success || !int.TryParse(alignment.Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var width))
			return value;

		return width < 0 ? value.PadRight(-width) : value.PadLeft(width);
	}

	private static string FormatTimestamp(DateTime timestamp, string format)
	{
		try
		{
			return timestamp.ToString(format);
		}
		catch (FormatException)
		{
			return timestamp.ToString(DefaultTimestampFormat);
		}
	}

	private static string GetDataText(IReturn result)
	{
		if (!result.TryGetData(out var data))
			return string.Empty;

		try
		{
			return data?.ToString() ?? "null";
		}
		catch (Exception)
		{
			return data!.GetType().Name;
		}
	}

	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;

		_channel?.Writer.TryComplete();
		try
		{
			_processingTask?.Wait(TimeSpan.FromSeconds(5));
		}
		catch (AggregateException ex)
		{
			Trace.TraceError("Return.Logging queue ended with an error: {0}", ex);
		}
	}
}
