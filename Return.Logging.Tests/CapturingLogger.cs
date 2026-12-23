using Microsoft.Extensions.Logging;

namespace Return.Logging.Tests;

internal sealed record LogRecord(LogLevel Level, string Text, Exception? Exception, IReadOnlyDictionary<string, object?> State, IReadOnlyDictionary<string, object?> Scope);

/// <summary>Biçimlenmiş metni, istisnayı, alanları ve kapsamı saklayan logger ve sağlayıcısı.</summary>
internal sealed class CapturingLogger : ILogger, ILoggerProvider, ILoggerFactory
{
	private Dictionary<string, object?> _scope = new();

	public List<LogRecord> Records { get; } = new();
	public List<string> Categories { get; } = new();
	public bool Enabled { get; set; } = true;

	/// <summary>Her yazımdan önce çalışır; istisna fırlatmak ya da bekletmek için.</summary>
	public Action? BeforeLog { get; set; }

	public LogRecord Single => Assert.Single(Records);

	public ILogger CreateLogger(string categoryName)
	{
		Categories.Add(categoryName);
		return this;
	}

	public void AddProvider(ILoggerProvider provider) { }
	public void Dispose() { }
	public bool IsEnabled(LogLevel logLevel) => Enabled;

	public IDisposable? BeginScope<TState>(TState state) where TState : notnull
	{
		_scope = ToDictionary(state);
		return new ScopeEnd(this);
	}

	public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
	{
		BeforeLog?.Invoke();
		Records.Add(new LogRecord(logLevel, formatter(state, exception), exception, ToDictionary(state), _scope));
	}

	private static Dictionary<string, object?> ToDictionary<TState>(TState state) =>
		state is IEnumerable<KeyValuePair<string, object?>> pairs ? pairs.ToDictionary(p => p.Key, p => p.Value) : new();

	private sealed class ScopeEnd(CapturingLogger logger) : IDisposable
	{
		public void Dispose() => logger._scope = new();
	}
}
