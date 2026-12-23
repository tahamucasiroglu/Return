using Return.Abstract;
using Return.Builder;
using Return.Extensions;
using Return.Factory;
using Return.Hooks;
using Return.Map.Abstract;
using Return.Map.Extensions;
using Return.Map.Mapping;
using Xunit;

namespace Return.Map.Tests;

public class ReturnMapResultTests : IDisposable
{
	private static readonly SimpleSource Source = new("a", 1);

	public static TheoryData<string> Overloads => new() { "global", "mapper" };

	public void Dispose()
	{
		ReturnHooks.OnCreated = null;
		StaticMapper.Reset();
	}

	private static IReturn<SimpleDest> Map(IReturn<SimpleSource> result, string overload, IReturnMapper? mapper = null)
	{
		mapper ??= new ReturnMapper();
		if (overload == "mapper")
			return result.Map<SimpleSource, SimpleDest>(mapper);

		ReturnMappingExtensions.Configure(mapper);
		return result.Map<SimpleSource, SimpleDest>();
	}

	[Theory, MemberData(nameof(Overloads))]
	public void Failure_ShouldKeepSeverityCodeAndContext(string overload)
	{
		var source = Result.Create().WithCritical("db").WithErrorCode(ReturnErrorCode.DatabaseError)
			.WithTraceId("t1").WithData<SimpleSource>(null).Build();

		var mapped = Map(source, overload);

		Assert.False(mapped.Status);
		Assert.Equal(Severity.Critical, mapped.Severity);
		Assert.Equal("db", mapped.Message);
		Assert.Equal(4001, mapped.ErrorCode);
		Assert.Equal("t1", mapped.Context?.TraceId);
	}

	[Theory, MemberData(nameof(Overloads))]
	public void Success_ShouldKeepWarningMessageCodeAndContext(string overload)
	{
		var source = Result.Create().WithWarning("eski veri").WithErrorCode(7)
			.WithTraceId("t1").WithData(Source).Build();

		var mapped = Map(source, overload);

		Assert.True(mapped.Status);
		Assert.Equal(Severity.Warning, mapped.Severity);
		Assert.Equal("eski veri", mapped.Message);
		Assert.Equal(7, mapped.ErrorCode);
		Assert.Equal("t1", mapped.Context?.TraceId);
		Assert.Equal("a", mapped.Data!.Name);
	}

	[Theory, MemberData(nameof(Overloads))]
	public void NullData_ShouldNotUseTheSuccessMessageAsError(string overload)
	{
		var source = Result.Create().WithSuccess("Kaydedildi").WithTraceId("t1").WithData<SimpleSource>(null).Build();

		var mapped = Map(source, overload);

		Assert.False(mapped.Status);
		Assert.Equal("Source data is null.", mapped.Message);
		Assert.Equal("t1", mapped.Context?.TraceId);
	}

	[Theory, MemberData(nameof(Overloads))]
	public void NullData_OnWarning_ShouldKeepItsExplanation(string overload)
	{
		var source = Result.Create().WithWarning("Kayıt silinmiş").WithErrorCode(ReturnErrorCode.NotFound)
			.WithData<SimpleSource>(null).Build();

		var mapped = Map(source, overload);

		Assert.False(mapped.Status);
		Assert.Equal("Kayıt silinmiş", mapped.Message);
		Assert.Equal(1001, mapped.ErrorCode);
	}

	[Theory, MemberData(nameof(Overloads))]
	public void MapperException_ShouldBecomeAFailedResult(string overload)
	{
		var source = Result.Ok(Source, "Getirildi").WithTraceId("t1");
		var exception = new FormatException("gizli ayrıntı");

		var mapped = Map(source, overload, new ThrowingMapper(exception));

		Assert.False(mapped.Status);
		Assert.Equal(Severity.Error, mapped.Severity);
		Assert.Same(exception, mapped.Exception);
		// Message istemciye gidebilir; istisna metni oraya yazılmaz.
		Assert.Equal("Mapping failed.", mapped.Message);
		Assert.Equal("t1", mapped.Context?.TraceId);
	}

	[Fact]
	public void MapperException_ShouldReachTheHookOnceAndComplete()
	{
		var source = Result.Ok(Source).WithTraceId("t1").WithContext("kiracı", 5);
		var seen = new List<IReturn>();
		var traces = new List<string?>();
		ReturnHooks.OnCreated = r => { seen.Add(r); traces.Add(r.Context?.TraceId); };

		var mapped = source.Map<SimpleSource, SimpleDest>(new ThrowingMapper(new FormatException()));

		Assert.Same(mapped, Assert.Single(seen));
		Assert.Equal("t1", Assert.Single(traces));
		Assert.Equal(source.Context, mapped.Context);
	}

	[Fact]
	public void Failure_ShouldNotBeReportedToTheHookAgain()
	{
		var source = Result.Fail<SimpleSource>("yok");
		var count = 0;
		ReturnHooks.OnCreated = _ => count++;

		source.Map<SimpleSource, SimpleDest>();

		Assert.Equal(0, count);
	}

	private sealed class ThrowingMapper : IReturnMapper
	{
		private readonly Exception _exception;

		public ThrowingMapper(Exception exception) => _exception = exception;

		public TDestination Map<TSource, TDestination>(TSource source) => throw _exception;
	}
}
