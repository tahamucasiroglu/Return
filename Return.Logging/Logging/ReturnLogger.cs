#pragma warning disable CS1591
using System.Text.RegularExpressions;
using System.Threading.Channels;
using Microsoft.Extensions.Logging;
using Return.Abstract;

namespace Return.Logging;

/// <summary>
/// [TR] Varsayılan IReturnLogger implementasyonu. Microsoft.Extensions.Logging.ILogger kullanır.
/// Async loglama Channel ile desteklenir. Template token'ları replace eder.
/// <para></para>
/// [EN] Default IReturnLogger implementation. Uses Microsoft.Extensions.Logging.ILogger.
/// Async logging supported via Channel. Replaces template tokens.
/// </summary>
public class ReturnLogger : IReturnLogger, IDisposable
{
	private readonly ILogger _logger;
	private readonly ReturnLoggingOptions _options;
	private readonly Channel<LogEntry>? _channel;
	private readonly Task? _processingTask;
	private bool _disposed;

	private readonly record struct LogEntry(IReturn Result, string? CustomMessage, LogLevel? Level, LogLanguage? Language, string? Template);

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
			_processingTask = ProcessChannelAsync();
		}
	}

	public void Log(IReturn result) => Log(result, null, null, null, null);

	public void Log(IReturn result, string? customMessage, LogLevel? level, LogLanguage? language, string? template)
	{
		if (_options.EnableAsyncLogging && _channel != null)
		{
			_channel.Writer.TryWrite(new LogEntry(result, customMessage, level, language, template));
		}
		else
		{
			WriteLog(result, customMessage, level, language, template);
		}
	}

	private async Task ProcessChannelAsync()
	{
		if (_channel == null) return;

		await foreach (var entry in _channel.Reader.ReadAllAsync())
		{
			WriteLog(entry.Result, entry.CustomMessage, entry.Level, entry.Language, entry.Template);
		}
	}

	private void WriteLog(IReturn result, string? customMessage, LogLevel? level, LogLanguage? language, string? template)
	{
		var lang = language ?? _options.Language;
		var tmpl = template ?? _options.Template;
		var logLevel = level ?? _options.SeverityToLogLevel(result.Severity);

		var formattedMessage = FormatTemplate(result, tmpl, lang, customMessage);

		_logger.Log(logLevel, formattedMessage);
	}

	private string FormatTemplate(IReturn result, string template, LogLanguage language, string? customMessage)
	{
		var message = string.IsNullOrEmpty(customMessage)
			? LogMessageProvider.GetMessage(result, language)
			: customMessage;

		var exceptionText = string.Empty;
		if (_options.IncludeException && result.Exception != null)
		{
			exceptionText = _options.IncludeStackTrace
				? result.Exception.ToString()
				: result.Exception.Message;
		}

		var dataText = string.Empty;
		if (_options.IncludeData && result is IReturn<object> typed)
		{
			dataText = typed.Data?.ToString() ?? "null";
		}

		var formatted = template
			.Replace("{Timestamp}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))
			.Replace("{Level}", result.Severity.ToString())
			.Replace("{Status}", result.Status.ToString())
			.Replace("{Severity}", result.Severity.ToString())
			.Replace("{Type}", result.GetType().Name)
			.Replace("{Message}", message)
			.Replace("{Exception}", exceptionText)
			.Replace("{Data}", dataText);

		// Handle {Timestamp:format} patterns
		formatted = Regex.Replace(formatted, @"\{Timestamp:([^}]+)\}", match =>
		{
			return DateTime.Now.ToString(match.Groups[1].Value);
		});

		return formatted;
	}

	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;

		_channel?.Writer.TryComplete();
		_processingTask?.Wait(TimeSpan.FromSeconds(5));
	}
}
