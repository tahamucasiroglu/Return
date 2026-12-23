using System;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Return.Map.Abstract;

namespace Return.Map.Mapping;

/// <summary>
/// [TR] Başka bir eşleyiciyi sarıp her dönüşümün başlangıcını, süresini ve hatasını loglar. Nesnenin içeriğini yazmaz.
/// <para></para>
/// [EN] Wraps another mapper and logs the start, duration and failure of each conversion. Never writes the object's content.
/// </summary>
internal sealed class LoggingReturnMapper : IReturnMapper
{
	private readonly IReturnMapper _inner;
	private readonly ILogger _logger;
	private readonly LogLevel _level;

	public LoggingReturnMapper(IReturnMapper inner, ILogger logger, LogLevel level)
	{
		_inner = inner;
		_logger = logger;
		_level = level;
	}

	public TDestination Map<TSource, TDestination>(TSource source)
	{
		Write(_level, null, "Mapping {SourceType} -> {DestinationType} started", typeof(TSource), typeof(TDestination));

		var start = Stopwatch.GetTimestamp();
		TDestination mapped;
		try
		{
			mapped = _inner.Map<TSource, TDestination>(source);
		}
		catch (Exception ex)
		{
			Write(LogLevel.Error, ex, "Mapping {SourceType} -> {DestinationType} failed after {ElapsedMs:0.###} ms",
				typeof(TSource), typeof(TDestination), GetElapsedMs(start));
			throw;
		}

		Write(_level, null, "Mapping {SourceType} -> {DestinationType} finished in {ElapsedMs:0.###} ms",
			typeof(TSource), typeof(TDestination), GetElapsedMs(start));
		return mapped;
	}

	private void Write(LogLevel level, Exception? exception, string template, params object[] values)
	{
		try
		{
			if (_logger.IsEnabled(level))
				_logger.Log(level, exception, template, values);
		}
		catch (Exception ex)
		{
			// Log yazılamadı diye dönüşüm başarısız sayılmaz.
			Trace.TraceError("Return.Map could not write a log entry: {0}", ex);
		}
	}

	// Stopwatch.GetElapsedTime net7.0 ile geldi.
	private static double GetElapsedMs(long start) =>
		(Stopwatch.GetTimestamp() - start) * 1000.0 / Stopwatch.Frequency;
}
