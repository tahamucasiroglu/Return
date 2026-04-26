using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Exporters.Csv;
using BenchmarkDotNet.Jobs;
using Return.Abstract;
using Return.Caching;
using Return.Concrete;
using Return.Extensions;
using Return.Factory;
using Return.Models;
using Return.Structs;
using Return.Hooks;
using PureConcrete = Return.Pure.Concrete;
using PureCaching = Return.Pure.Caching;
using PureFactory = Return.Pure.Factory;

namespace ReturnBenchmarks;

/// <summary>
/// [TR] Return kütüphanesi performans benchmark'ları.
/// Class vs Struct, Warning/Critical, Severity, Hooks, Async Extensions dahil.
/// <para></para>
/// [EN] Performance benchmarks for the Return library.
/// Class vs Struct, Warning/Critical, Severity, Hooks, Async Extensions included.
/// </summary>
[Config(typeof(BenchmarkConfig))]
[MemoryDiagnoser]
[RankColumn]
public class ReturnBenchmark
{
	private IReturn<string> _cachedSuccess = null!;
	private IReturn<string> _cachedError = null!;
	private string _sampleData = "BenchmarkTestData";
	private Exception _sampleException = null!;

	[GlobalSetup]
	public void GlobalSetup()
	{
		ReturnHooks.OnCreated = null; // hooks disabled by default
		_cachedSuccess = new SuccessReturn<string>(_sampleData);
		_cachedError = new ErrorReturn<string>(errorCode: default, "Error message", null);
		_sampleException = new InvalidOperationException("Test exception");
	}

	// ============================================================
	// 1. CLASS vs STRUCT — NESNE OLUŞTURMA
	// ============================================================

	[Benchmark(Description = "CLASS: SuccessReturn()")]
	[BenchmarkCategory("ClassVsStruct")]
	public SuccessReturn Class_SuccessReturn_Empty() => new();

	[Benchmark(Description = "STRUCT: SuccessReturnStruct()")]
	[BenchmarkCategory("ClassVsStruct")]
	public SuccessReturnStruct Struct_SuccessReturn_Empty() => new();

	[Benchmark(Description = "CLASS: SuccessReturn<T>(data)")]
	[BenchmarkCategory("ClassVsStruct")]
	public SuccessReturn<string> Class_SuccessReturnT_Data() => new(_sampleData);

	[Benchmark(Description = "STRUCT: SuccessReturnStruct<T>(data)")]
	[BenchmarkCategory("ClassVsStruct")]
	public SuccessReturnStruct<string> Struct_SuccessReturnT_Data() => new(_sampleData);

	[Benchmark(Description = "CLASS: ErrorReturn()")]
	[BenchmarkCategory("ClassVsStruct")]
	public ErrorReturn Class_ErrorReturn_Empty() => new();

	[Benchmark(Description = "STRUCT: ErrorReturnStruct()")]
	[BenchmarkCategory("ClassVsStruct")]
	public ErrorReturnStruct Struct_ErrorReturn_Empty() => new();

	[Benchmark(Description = "CLASS: ErrorReturn<T>(msg)")]
	[BenchmarkCategory("ClassVsStruct")]
	public ErrorReturn<string> Class_ErrorReturnT_Msg() => new(errorCode: default, "Hata", null);

	[Benchmark(Description = "STRUCT: ErrorReturnStruct<T>(msg)")]
	[BenchmarkCategory("ClassVsStruct")]
	public ErrorReturnStruct<string> Struct_ErrorReturnT_Msg() => new(Message: "Hata");

	// ============================================================
	// 2. WARNING & CRITICAL — YENI TIPLER
	// ============================================================

	[Benchmark(Description = "CLASS: WarningReturn()")]
	[BenchmarkCategory("WarningCritical")]
	public WarningReturn Class_WarningReturn_Empty() => new();

	[Benchmark(Description = "STRUCT: WarningReturnStruct()")]
	[BenchmarkCategory("WarningCritical")]
	public WarningReturnStruct Struct_WarningReturn_Empty() => new();

	[Benchmark(Description = "CLASS: WarningReturn<T>(data,msg)")]
	[BenchmarkCategory("WarningCritical")]
	public WarningReturn<int> Class_WarningReturnT_Data() => new(42, "threshold");

	[Benchmark(Description = "STRUCT: WarningReturnStruct<T>(data)")]
	[BenchmarkCategory("WarningCritical")]
	public WarningReturnStruct<int> Struct_WarningReturnT_Data() => new(42);

	[Benchmark(Description = "CLASS: CriticalReturn(msg)")]
	[BenchmarkCategory("WarningCritical")]
	public CriticalReturn Class_CriticalReturn_Msg() => new("crash");

	[Benchmark(Description = "STRUCT: CriticalReturnStruct()")]
	[BenchmarkCategory("WarningCritical")]
	public CriticalReturnStruct Struct_CriticalReturn_Empty() => new();

	[Benchmark(Description = "CLASS: CriticalReturn<T>(msg)")]
	[BenchmarkCategory("WarningCritical")]
	public CriticalReturn<string> Class_CriticalReturnT_Msg() => new(errorCode: default, "system down", null);

	[Benchmark(Description = "STRUCT: CriticalReturnStruct<T>(data)")]
	[BenchmarkCategory("WarningCritical")]
	public CriticalReturnStruct<int> Struct_CriticalReturnT_Data() => new(0);

	// ============================================================
	// 3. SEVERITY PROPERTY ERİŞİMİ
	// ============================================================

	[Benchmark(Description = "CLASS: Severity (Success)")]
	[BenchmarkCategory("Severity")]
	public Severity Class_Severity_Success() => _cachedSuccess.Severity;

	[Benchmark(Description = "CLASS: Severity (Error)")]
	[BenchmarkCategory("Severity")]
	public Severity Class_Severity_Error() => _cachedError.Severity;

	[Benchmark(Description = "STRUCT: Severity (Success)")]
	[BenchmarkCategory("Severity")]
	public Severity Struct_Severity_Success() => new SuccessReturnStruct<string>(_sampleData).Severity;

	[Benchmark(Description = "STRUCT: Severity (Error)")]
	[BenchmarkCategory("Severity")]
	public Severity Struct_Severity_Error() => new ErrorReturnStruct<string>(Message: "err").Severity;

	// ============================================================
	// 4. CACHE vs NEW vs STRUCT
	// ============================================================

	[Benchmark(Description = "CACHE: ReturnCache.Success")]
	[BenchmarkCategory("Cache")]
	public SuccessReturn Cache_Success() => ReturnCache.Success;

	[Benchmark(Description = "CLASS: new SuccessReturn()")]
	[BenchmarkCategory("Cache")]
	public SuccessReturn New_Success_Class() => new();

	[Benchmark(Description = "STRUCT: new SuccessReturnStruct()")]
	[BenchmarkCategory("Cache")]
	public SuccessReturnStruct New_Success_Struct() => new();

	// ============================================================
	// 5. HOOKS — ON CREATED OVERHEAD
	// ============================================================

	[Benchmark(Description = "HOOKS: SuccessReturn (no hook)")]
	[BenchmarkCategory("Hooks")]
	public SuccessReturn Hooks_NoHook() => new();

	[Benchmark(Description = "HOOKS: SuccessReturn (empty hook)")]
	[BenchmarkCategory("Hooks")]
	public SuccessReturn Hooks_EmptyHook()
	{
		ReturnHooks.OnCreated = _ => { };
		try { return new SuccessReturn(); }
		finally { ReturnHooks.OnCreated = null; }
	}

	[Benchmark(Description = "HOOKS: SuccessReturn (capture hook)")]
	[BenchmarkCategory("Hooks")]
	public SuccessReturn Hooks_CaptureHook()
	{
		IReturn? captured = null;
		ReturnHooks.OnCreated = r => captured = r;
		try { return new SuccessReturn(); }
		finally { ReturnHooks.OnCreated = null; }
	}

	// ============================================================
	// 6. FACTORY — Result.Ok/Fail/Warn/Critical
	// ============================================================

	[Benchmark(Description = "FACTORY: Result.Ok()")]
	[BenchmarkCategory("Factory")]
	public IReturn Factory_Ok() => Result.Ok();

	[Benchmark(Description = "FACTORY: Result.Ok(data)")]
	[BenchmarkCategory("Factory")]
	public IReturn<string> Factory_OkT() => Result.Ok<string>(_sampleData);

	[Benchmark(Description = "FACTORY: Result.Fail(msg)")]
	[BenchmarkCategory("Factory")]
	public IReturn Factory_Fail() => Result.Fail("error");

	[Benchmark(Description = "FACTORY: Result.Fail<T>(msg)")]
	[BenchmarkCategory("Factory")]
	public IReturn<string> Factory_FailT() => Result.Fail<string>("error");

	[Benchmark(Description = "FACTORY: Result.Warn(msg)")]
	[BenchmarkCategory("Factory")]
	public IReturn Factory_Warn() => Result.Warn("warning");

	[Benchmark(Description = "FACTORY: Result.Critical(msg)")]
	[BenchmarkCategory("Factory")]
	public IReturn Factory_Critical() => Result.Critical("critical");

	[Benchmark(Description = "NEW: new SuccessReturn() (compare)")]
	[BenchmarkCategory("Factory")]
	public IReturn New_SuccessReturn_Compare() => new SuccessReturn();

	[Benchmark(Description = "NEW: new WarningReturn() (compare)")]
	[BenchmarkCategory("Factory")]
	public IReturn New_WarningReturn_Compare() => new WarningReturn();

	[Benchmark(Description = "NEW: new CriticalReturn() (compare)")]
	[BenchmarkCategory("Factory")]
	public IReturn New_CriticalReturn_Compare() => new CriticalReturn();

	// ============================================================
	// 7. EXTENSION METHODS
	// ============================================================

	[Benchmark(Description = "EXT: IsSuccess()")]
	[BenchmarkCategory("Extensions")]
	public bool Ext_IsSuccess() => _cachedSuccess.IsSuccess();

	[Benchmark(Description = "EXT: IsError()")]
	[BenchmarkCategory("Extensions")]
	public bool Ext_IsError() => _cachedSuccess.IsError();

	[Benchmark(Description = "EXT: GetDataOrDefault()")]
	[BenchmarkCategory("Extensions")]
	public string? Ext_GetDataOrDefault() => _cachedSuccess.GetDataOrDefault("fallback");

	[Benchmark(Description = "EXT: Match(success, error)")]
	[BenchmarkCategory("Extensions")]
	public string Ext_Match() => _cachedSuccess.Match(
		data => data ?? "null",
		err => err.Message ?? "error");

	[Benchmark(Description = "EXT: OnSuccess(action)")]
	[BenchmarkCategory("Extensions")]
	public IReturn<string> Ext_OnSuccess() => _cachedSuccess.OnSuccess(d => { var _ = d; });

	[Benchmark(Description = "EXT: OnError(action)")]
	[BenchmarkCategory("Extensions")]
	public IReturn<string> Ext_OnError() => _cachedError.OnError(e => { var _ = e.Message; });

	// ============================================================
	// 8. EQUALITY — CLASS vs STRUCT
	// ============================================================

	[Benchmark(Description = "CLASS: Record Equals")]
	[BenchmarkCategory("Equality")]
	public bool Class_Equals()
	{
		var a = new SuccessReturn<string>(_sampleData);
		var b = new SuccessReturn<string>(_sampleData);
		return a.Equals(b);
	}

	[Benchmark(Description = "STRUCT: Record Equals")]
	[BenchmarkCategory("Equality")]
	public bool Struct_Equals()
	{
		var a = new SuccessReturnStruct<string>(_sampleData);
		var b = new SuccessReturnStruct<string>(_sampleData);
		return a.Equals(b);
	}

	[Benchmark(Description = "CLASS: GetHashCode")]
	[BenchmarkCategory("Equality")]
	public int Class_GetHashCode() => _cachedSuccess.GetHashCode();

	[Benchmark(Description = "STRUCT: GetHashCode")]
	[BenchmarkCategory("Equality")]
	public int Struct_GetHashCode() => new SuccessReturnStruct<string>(_sampleData).GetHashCode();

	// ============================================================
	// 9. INTERFACE CASTING — BOXING MALIYETI
	// ============================================================

	[Benchmark(Description = "STRUCT → IReturn (boxing)")]
	[BenchmarkCategory("Casting")]
	public IReturn Struct_Boxing_To_IReturn() => new SuccessReturnStruct<string>(_sampleData);

	[Benchmark(Description = "CLASS → IReturn")]
	[BenchmarkCategory("Casting")]
	public IReturn Class_To_IReturn() => new SuccessReturn<string>(_sampleData);

	// ============================================================
	// 10. IMPLICIT CONVERSION
	// ============================================================

	[Benchmark(Description = "IMPLICIT: T → SuccessReturn<T>")]
	[BenchmarkCategory("Implicit")]
	public SuccessReturn<string> Implicit_Class() => _sampleData;

	[Benchmark(Description = "IMPLICIT: T → SuccessReturnStruct<T>")]
	[BenchmarkCategory("Implicit")]
	public SuccessReturnStruct<string> Implicit_Struct() => _sampleData;

	[Benchmark(Description = "EXPLICIT: new SuccessReturn<T>(data)")]
	[BenchmarkCategory("Implicit")]
	public SuccessReturn<string> Explicit_Class() => new SuccessReturn<string>(_sampleData);

	// ============================================================
	// 11. NULLDATA — LAZY EXCEPTION
	// ============================================================

	[Benchmark(Description = "NullDataError<T> (no exception)")]
	[BenchmarkCategory("NullData")]
	public NullDataError<string> NullDataError_Lazy() => new("Veri bulunamadı");

	[Benchmark(Description = "NullDataSuccess<T> (no exception)")]
	[BenchmarkCategory("NullData")]
	public NullDataSuccess<string> NullDataSuccess_Lazy() => new("Veri yok");

	[Benchmark(Description = "NullDataError<T> (with exception)")]
	[BenchmarkCategory("NullData")]
	public NullDataError<string> NullDataError_WithException() => new("Veri bulunamadı", _sampleException);

/// <summary>
/// [TR] Benchmark yapılandırması.
/// <para></para>
/// [EN] Benchmark configuration.
/// </summary>
public class BenchmarkConfig : ManualConfig
{
	public BenchmarkConfig()
	{
		AddJob(Job.ShortRun
			.WithWarmupCount(3)
			.WithIterationCount(10));

		AddExporter(MarkdownExporter.GitHub);
		AddExporter(CsvExporter.Default);
		AddExporter(HtmlExporter.Default);
		AddColumn(StatisticColumn.P95);
		AddColumn(StatisticColumn.StdDev);

		WithOption(ConfigOptions.JoinSummary, true);
	}
}

	// ============================================================
	// 12. PURE vs FULL — CREATION OVERHEAD COMPARISON
	// ============================================================

	[Benchmark(Description = "PURE: new SuccessReturn()")]
	[BenchmarkCategory("PureVsFull")]
	public PureConcrete.SuccessReturn Pure_SuccessReturn_Empty() => new();

	[Benchmark(Description = "FULL: new SuccessReturn()")]
	[BenchmarkCategory("PureVsFull")]
	public SuccessReturn Full_SuccessReturn_Empty() => new();

	[Benchmark(Description = "PURE: new SuccessReturn<T>(data)")]
	[BenchmarkCategory("PureVsFull")]
	public PureConcrete.SuccessReturn<string> Pure_SuccessReturnT_Data() => new(_sampleData);

	[Benchmark(Description = "FULL: new SuccessReturn<T>(data)")]
	[BenchmarkCategory("PureVsFull")]
	public SuccessReturn<string> Full_SuccessReturnT_Data() => new(_sampleData);

	[Benchmark(Description = "PURE: new ErrorReturn()")]
	[BenchmarkCategory("PureVsFull")]
	public PureConcrete.ErrorReturn Pure_ErrorReturn_Empty() => new();

	[Benchmark(Description = "FULL: new ErrorReturn()")]
	[BenchmarkCategory("PureVsFull")]
	public ErrorReturn Full_ErrorReturn_Empty() => new();

	[Benchmark(Description = "PURE: Cache.Success")]
	[BenchmarkCategory("PureVsFull")]
	public PureConcrete.SuccessReturn Pure_Cache_Success() => PureCaching.ReturnCache.Success;

	[Benchmark(Description = "FULL: Cache.Success")]
	[BenchmarkCategory("PureVsFull")]
	public SuccessReturn Full_Cache_Success() => ReturnCache.Success;
	}
