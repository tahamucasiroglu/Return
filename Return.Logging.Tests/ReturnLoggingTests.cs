#pragma warning disable CS1591
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Return.Abstract;
using Return.Factory;
using Return.Logging;
using Xunit;

namespace Return.Logging.Tests;

public class ReturnLoggingTests
{
	private static (ReturnLogger logger, List<LogLevel> logLevels) CreateLogger(bool async = false)
	{
		var logLevels = new List<LogLevel>();
		var msLogger = new TestLogger(logLevels);
		var options = new ReturnLoggingOptions { EnableAsyncLogging = async };
		var logger = new ReturnLogger(msLogger, options);
		return (logger, logLevels);
	}

	// ============================================================
	// LogMessageProvider
	// ============================================================

	[Fact]
	public void LogMessageProvider_English_Success()
	{
		var result = Result.Ok("test");
		var msg = LogMessageProvider.GetMessage(result, LogLanguage.English);
		Assert.Contains("successfully", msg);
		Assert.Contains("SuccessReturn", msg);
	}

	[Fact]
	public void LogMessageProvider_Turkish_Success()
	{
		var result = Result.Ok("test");
		var msg = LogMessageProvider.GetMessage(result, LogLanguage.Turkish);
		Assert.Contains("başarıyla", msg);
	}

	[Fact]
	public void LogMessageProvider_English_Error()
	{
		var result = Result.Fail("error msg");
		var msg = LogMessageProvider.GetMessage(result, LogLanguage.English);
		Assert.Contains("failed", msg);
		Assert.Contains("error msg", msg);
	}

	[Fact]
	public void LogMessageProvider_Turkish_Error()
	{
		var result = Result.Fail("hata mesajı");
		var msg = LogMessageProvider.GetMessage(result, LogLanguage.Turkish);
		Assert.Contains("başarısız", msg);
	}

	[Fact]
	public void LogMessageProvider_English_Critical()
	{
		var result = Result.Critical("crit");
		var msg = LogMessageProvider.GetMessage(result, LogLanguage.English);
		Assert.Contains("CRITICAL", msg);
	}

	[Fact]
	public void LogMessageProvider_English_Warning()
	{
		var result = Result.Warn("warn msg");
		var msg = LogMessageProvider.GetMessage(result, LogLanguage.English);
		Assert.Contains("warning", msg);
	}

	// ============================================================
	// LogTemplate
	// ============================================================

	[Fact]
	public void LogTemplate_Has_Minimal()
	{
		Assert.Contains("{Level}", LogTemplate.Minimal);
		Assert.Contains("{Message}", LogTemplate.Minimal);
	}

	[Fact]
	public void LogTemplate_Has_Default()
	{
		Assert.Contains("{Timestamp", LogTemplate.Default);
		Assert.Contains("{Level}", LogTemplate.Default);
		Assert.Contains("{Type}", LogTemplate.Default);
	}

	[Fact]
	public void LogTemplate_Has_Detailed()
	{
		Assert.Contains("{Status}", LogTemplate.Detailed);
		Assert.Contains("{Severity}", LogTemplate.Detailed);
		Assert.Contains("{Exception}", LogTemplate.Detailed);
	}

	[Fact]
	public void LogTemplate_Has_Compact()
	{
		Assert.Contains("{Level", LogTemplate.Compact);
	}

	// ============================================================
	// ReturnLoggingOptions
	// ============================================================

	[Fact]
	public void Options_Defaults()
	{
		var opts = new ReturnLoggingOptions();
		Assert.True(opts.EnableAutoLogging);
		Assert.Equal(Severity.Error, opts.AutoLogMinSeverity);
		Assert.Equal(LogLanguage.English, opts.Language);
		Assert.Equal(LogTemplate.Default, opts.Template);
		Assert.False(opts.IncludeData);
		Assert.True(opts.IncludeException);
		Assert.False(opts.IncludeStackTrace);
		Assert.Null(opts.Filter);
		Assert.True(opts.EnableAsyncLogging);
	}

	[Fact]
	public void Options_Severity_Mapping()
	{
		var opts = new ReturnLoggingOptions();
		Assert.Equal(LogLevel.Information, opts.SeverityToLogLevel(Severity.Success));
		Assert.Equal(LogLevel.Warning, opts.SeverityToLogLevel(Severity.Warning));
		Assert.Equal(LogLevel.Error, opts.SeverityToLogLevel(Severity.Error));
		Assert.Equal(LogLevel.Critical, opts.SeverityToLogLevel(Severity.Critical));
	}

	// ============================================================
	// ReturnLogger sync
	// ============================================================

	[Fact]
	public void Logger_Sync_Logs_Error()
	{
		var (logger, logLevels) = CreateLogger(async: false);
		var result = Result.Fail("test error");
		logger.Log(result);
		Assert.Single(logLevels);
		Assert.Equal(LogLevel.Error, logLevels[0]);
	}

	[Fact]
	public void Logger_Sync_Logs_Success()
	{
		var (logger, logLevels) = CreateLogger(async: false);
		var result = Result.Ok("ok");
		logger.Log(result);
		Assert.Single(logLevels);
		Assert.Equal(LogLevel.Information, logLevels[0]);
	}

	[Fact]
	public void Logger_Sync_Custom_Level()
	{
		var (logger, logLevels) = CreateLogger(async: false);
		var result = Result.Fail("error");
		logger.Log(result, "custom", LogLevel.Warning, null, null);
		Assert.Single(logLevels);
		Assert.Equal(LogLevel.Warning, logLevels[0]);
	}

	[Fact]
	public void Logger_Dispose_Does_Not_Throw()
	{
		var (logger, _) = CreateLogger(async: true);
		logger.Dispose();
	}

	// ============================================================
	// ReturnLogExtensions
	// ============================================================

	[Fact]
	public void LogExtensions_Log_Returns_Original()
	{
		var logLevels = new List<LogLevel>();
		ReturnLogExtensions.SetLogger(new ReturnLogger(new TestLogger(logLevels), new ReturnLoggingOptions { EnableAsyncLogging = false }));

		var result = Result.Fail("error");
		var returned = result.Log();
		Assert.Same(result, returned);
		Assert.Single(logLevels);
	}

	[Fact]
	public void LogExtensions_LogWarning_Returns_Original()
	{
		var logLevels = new List<LogLevel>();
		ReturnLogExtensions.SetLogger(new ReturnLogger(new TestLogger(logLevels), new ReturnLoggingOptions { EnableAsyncLogging = false }));

		var result = Result.Warn("warn");
		var returned = result.LogWarning();
		Assert.Same(result, returned);
	}

	[Fact]
	public void LogExtensions_LogError_Returns_Original()
	{
		var logLevels = new List<LogLevel>();
		ReturnLogExtensions.SetLogger(new ReturnLogger(new TestLogger(logLevels), new ReturnLoggingOptions { EnableAsyncLogging = false }));

		var result = Result.Fail("error");
		var returned = result.LogError();
		Assert.Same(result, returned);
	}

	[Fact]
	public void LogExtensions_LogCritical_Returns_Original()
	{
		var logLevels = new List<LogLevel>();
		ReturnLogExtensions.SetLogger(new ReturnLogger(new TestLogger(logLevels), new ReturnLoggingOptions { EnableAsyncLogging = false }));

		var result = Result.Critical("crit");
		var returned = result.LogCritical();
		Assert.Same(result, returned);
	}

	[Fact]
	public void LogExtensions_LogTurkish_Returns_Original()
	{
		var logLevels = new List<LogLevel>();
		ReturnLogExtensions.SetLogger(new ReturnLogger(new TestLogger(logLevels), new ReturnLoggingOptions { EnableAsyncLogging = false }));

		var result = Result.Ok("ok");
		var returned = result.LogTurkish();
		Assert.Same(result, returned);
	}

	// ============================================================
	// IReturnLogger interface
	// ============================================================

	[Fact]
	public void IReturnLogger_Has_Two_Methods()
	{
		var methods = typeof(IReturnLogger).GetMethods();
		Assert.Equal(2, methods.Length);
	}

	// Helper test logger
	private class TestLogger : ILogger
	{
		private readonly List<LogLevel> _logLevels;

		public TestLogger(List<LogLevel> logLevels) => _logLevels = logLevels;

		public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
		public bool IsEnabled(LogLevel logLevel) => true;
		public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
			=> _logLevels.Add(logLevel);
	}
}
