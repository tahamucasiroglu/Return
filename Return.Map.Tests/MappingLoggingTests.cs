using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Return.Abstract;
using Return.Factory;
using Return.Map.Abstract;
using Return.Map.Configuration;
using Return.Map.DependencyInjection;
using Return.Map.Extensions;
using Return.Map.Mapping;
using Xunit;

namespace Return.Map.Tests;

public class MappingLoggingTests : IDisposable
{
	public record Person(string Name)
	{
		public static explicit operator PersonDto(Person p) => new(p.Name);
	}
	public record PersonDto(string Name);

	private const string Secret = "kisisel-veri";
	private readonly ListLogger _logger = new();

	public void Dispose() => StaticMapper.Reset();

	private static ReturnMapper OperatorMapper() =>
		new(new MapperConfiguration().Use<Person, PersonDto>(p => (PersonDto)p));

	private static ReturnMapper BrokenMapper(Exception exception) =>
		new(new MapperConfiguration().Use<Person, PersonDto>(_ => throw exception));

	[Fact]
	public void Success_ShouldLogStartAndFinishWithTypesAndDuration()
	{
		var mapped = Result.Ok(new Person("Taha")).Map<Person, PersonDto>(OperatorMapper().WithLogging(_logger));

		Assert.Equal("Taha", mapped.Data!.Name);
		Assert.Equal(2, _logger.Entries.Count);
		Assert.All(_logger.Entries, e =>
		{
			Assert.Equal(LogLevel.Debug, e.Level);
			Assert.Equal(typeof(Person), e.Values["SourceType"]);
			Assert.Equal(typeof(PersonDto), e.Values["DestinationType"]);
		});
		Assert.EndsWith("started", _logger.Entries[0].Text);
		Assert.Contains("finished in", _logger.Entries[1].Text);
		Assert.InRange((double)_logger.Entries[1].Values["ElapsedMs"]!, 0, 60_000);
	}

	[Fact]
	public void Failure_ShouldBeLoggedAsErrorAndReturnAFailedResult()
	{
		var exception = new FormatException("bozuk");

		var mapped = Result.Ok(new Person("Taha")).Map<Person, PersonDto>(BrokenMapper(exception).WithLogging(_logger));

		Assert.False(mapped.Status);
		Assert.Same(exception, mapped.Exception);
		Assert.Equal(2, _logger.Entries.Count);
		var entry = _logger.Entries[1];
		Assert.Equal(LogLevel.Error, entry.Level);
		Assert.Same(exception, entry.Exception);
		Assert.Contains("failed after", entry.Text);
		Assert.Equal(typeof(Person), entry.Values["SourceType"]);
	}

	[Fact]
	public void DirectCall_ShouldLogAndRethrow()
	{
		var exception = new FormatException();

		Assert.Same(exception, Assert.Throws<FormatException>(() =>
			BrokenMapper(exception).WithLogging(_logger).Map<Person, PersonDto>(new("a"))));
		Assert.Equal(LogLevel.Error, _logger.Entries[^1].Level);
	}

	[Fact]
	public void Content_ShouldNeverBeLogged()
	{
		OperatorMapper().WithLogging(_logger).Map<Person, PersonDto>(new(Secret));
		Result.Ok(new Person(Secret)).Map<Person, PersonDto>(BrokenMapper(new FormatException()).WithLogging(_logger));

		Assert.Equal(4, _logger.Entries.Count);
		Assert.All(_logger.Entries, e =>
		{
			Assert.DoesNotContain(Secret, e.Text);
			Assert.DoesNotContain(e.Values, v => v.Value?.ToString()?.Contains(Secret) == true);
		});
	}

	[Fact]
	public void Level_ShouldBeAdjustable()
	{
		_logger.MinLevel = LogLevel.Information;
		OperatorMapper().WithLogging(_logger).Map<Person, PersonDto>(new("a"));
		Assert.Empty(_logger.Entries);

		OperatorMapper().WithLogging(_logger, LogLevel.Information).Map<Person, PersonDto>(new("a"));
		Assert.Equal(2, _logger.Entries.Count);
	}

	[Fact]
	public void AnyMapper_ShouldBeLoggable()
	{
		IReturnMapper mapper = new CountingMapper(new CallCounter()).WithLogging(_logger);

		mapper.Map<List<SimpleSource>, List<SimpleDest>>(new() { new("a", 1), new("b", 2) });

		// Liste tek dönüşümdür; öğe başına kayıt log'u doldururdu.
		Assert.Equal(2, _logger.Entries.Count);
	}

	[Fact]
	public void BrokenLogger_ShouldNotBreakTheMapping()
	{
		_logger.Throws = true;

		var mapped = Result.Ok(new Person("Taha")).Map<Person, PersonDto>(OperatorMapper().WithLogging(_logger));

		Assert.True(mapped.Status);
	}

	[Fact]
	public void NullArguments_ShouldThrow()
	{
		Assert.Throws<ArgumentNullException>(() => ((IReturnMapper)null!).WithLogging(_logger));
		Assert.Throws<ArgumentNullException>(() => new ReturnMapper().WithLogging(null!));
	}

	[Fact]
	public void WithoutDI_ShouldLogInTheChain()
	{
		ReturnMappingExtensions.Configure(OperatorMapper().WithLogging(_logger));

		Result.Ok(new Person("a")).Map<Person, PersonDto>();

		Assert.Equal(2, _logger.Entries.Count);
	}

	[Fact]
	public void WithDI_ShouldLogInTheChainUnderTheMapperCategory()
	{
		using var provider = new ServiceCollection()
			.AddLogging(b => b.SetMinimumLevel(LogLevel.Debug).AddProvider(new ListLoggerProvider(_logger)))
			.AddSingleton<IReturnMapper>(sp => OperatorMapper().WithLogging(sp.GetRequiredService<ILogger<ReturnMapper>>()))
			.BuildServiceProvider();
		provider.UseReturnMapper();

		Result.Ok(new Person("a")).Map<Person, PersonDto>();

		Assert.Equal(2, _logger.Entries.Count);
		Assert.Equal("Return.Map.Mapping.ReturnMapper", _logger.Category);
	}
}

public sealed record LogRecord(LogLevel Level, string Text, Exception? Exception, IReadOnlyDictionary<string, object?> Values);

public sealed class ListLogger : ILogger
{
	public List<LogRecord> Entries { get; } = new();
	public LogLevel MinLevel { get; set; } = LogLevel.Trace;
	public bool Throws { get; set; }
	public string? Category { get; set; }

	public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
	public bool IsEnabled(LogLevel logLevel) => logLevel >= MinLevel;

	public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
	{
		if (Throws)
			throw new InvalidOperationException("log yazılamadı");
		if (IsEnabled(logLevel))
			Entries.Add(new LogRecord(logLevel, formatter(state, exception), exception,
				((IEnumerable<KeyValuePair<string, object?>>)state!).ToDictionary(p => p.Key, p => p.Value)));
	}
}

public sealed class ListLoggerProvider : ILoggerProvider
{
	private readonly ListLogger _logger;

	public ListLoggerProvider(ListLogger logger) => _logger = logger;

	public ILogger CreateLogger(string categoryName)
	{
		_logger.Category = categoryName;
		return _logger;
	}

	public void Dispose() { }
}
