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

namespace ReturnBenchmarks;

/// <summary>
/// [TR] Return kütüphanesi performans benchmark'ları.
/// Class vs Struct karşılaştırması, cache, property erişimi, lazy exception,
/// Factory, Extension Methods, Implicit Conversion testleri.
/// <para></para>
/// [EN] Performance benchmarks for the Return library.
/// Class vs Struct comparison, cache, property access, lazy exception,
/// Factory, Extension Methods, Implicit Conversion tests.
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
		_cachedSuccess = new SuccessReturn<string>(_sampleData);
		_cachedError = new ErrorReturn<string>("Error message");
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

	[Benchmark(Description = "CLASS: ErrorReturn<T>(mesaj)")]
	[BenchmarkCategory("ClassVsStruct")]
	public ErrorReturn<string> Class_ErrorReturnT_Msg() => new("Hata");

	[Benchmark(Description = "STRUCT: ErrorReturnStruct<T>(mesaj)")]
	[BenchmarkCategory("ClassVsStruct")]
	public ErrorReturnStruct<string> Struct_ErrorReturnT_Msg() => new(Message: "Hata");

	// ============================================================
	// 2. CACHE vs NEW vs STRUCT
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
	// 3. NULLDATA — LAZY EXCEPTION ÖNCESİ VS SONRASI
	// ============================================================

	[Benchmark(Description = "NullDataError<T> (lazy - no exception)")]
	[BenchmarkCategory("NullData")]
	public NullDataError<string> NullDataError_Lazy() => new("Veri bulunamadı");

	[Benchmark(Description = "NullDataSuccess<T> (lazy - no exception)")]
	[BenchmarkCategory("NullData")]
	public NullDataSuccess<string> NullDataSuccess_Lazy() => new("Veri yok");

	[Benchmark(Description = "NullDataError<T> (explicit exception)")]
	[BenchmarkCategory("NullData")]
	public NullDataError<string> NullDataError_WithException() => new("Veri bulunamadı", _sampleException);

	// ============================================================
	// 4. STRUCT PROPERTY ERİŞİMİ
	// ============================================================

	[Benchmark(Description = "STRUCT: Status property")]
	[BenchmarkCategory("StructProperty")]
	public bool Struct_Read_Status() => new SuccessReturnStruct<string>(_sampleData).Status;

	[Benchmark(Description = "STRUCT: IsDataNull")]
	[BenchmarkCategory("StructProperty")]
	public bool Struct_Read_IsDataNull() => new SuccessReturnStruct<string>(_sampleData).IsDataNull;

	[Benchmark(Description = "STRUCT: IsDataNotNull")]
	[BenchmarkCategory("StructProperty")]
	public bool Struct_Read_IsDataNotNull() => new SuccessReturnStruct<string>(_sampleData).IsDataNotNull;

	[Benchmark(Description = "STRUCT: CheckStatusAndData")]
	[BenchmarkCategory("StructProperty")]
	public bool Struct_Read_CheckStatusAndData() => new SuccessReturnStruct<string>(_sampleData).CheckStatusAndData;

	// ============================================================
	// 5. CLASS PROPERTY ERİŞİMİ (karşılaştırma için)
	// ============================================================

	[Benchmark(Description = "CLASS: Status property")]
	[BenchmarkCategory("ClassProperty")]
	public bool Class_Read_Status() => _cachedSuccess.Status;

	[Benchmark(Description = "CLASS: IsDataNull")]
	[BenchmarkCategory("ClassProperty")]
	public bool Class_Read_IsDataNull() => _cachedSuccess.IsDataNull;

	[Benchmark(Description = "CLASS: CheckStatusAndData")]
	[BenchmarkCategory("ClassProperty")]
	public bool Class_Read_CheckStatusAndData() => _cachedSuccess.CheckStatusAndData;

	// ============================================================
	// 6. EQUALITY — CLASS vs STRUCT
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
	// 7. TOSTRING — CLASS vs STRUCT
	// ============================================================

	[Benchmark(Description = "CLASS: ToString")]
	[BenchmarkCategory("ToString")]
	public string Class_ToString() => _cachedSuccess.ToString()!;

	[Benchmark(Description = "STRUCT: ToString")]
	[BenchmarkCategory("ToString")]
	public string Struct_ToString() => new SuccessReturnStruct<string>(_sampleData).ToString()!;

	// ============================================================
	// 8. INTERFACE CASTING — BOXING MALİYETİ
	// ============================================================

	[Benchmark(Description = "STRUCT → IReturn (boxing)")]
	[BenchmarkCategory("Casting")]
	public IReturn Struct_Boxing_To_IReturn() => new SuccessReturnStruct<string>(_sampleData);

	[Benchmark(Description = "CLASS → IReturn")]
	[BenchmarkCategory("Casting")]
	public IReturn Class_To_IReturn() => new SuccessReturn<string>(_sampleData);

	// ============================================================
	// 9. FACTORY — Result.Ok() vs new SuccessReturn()
	// ============================================================

	[Benchmark(Description = "FACTORY: Result.Ok()")]
	[BenchmarkCategory("Factory")]
	public IReturn Factory_Ok() => Result.Ok();

	[Benchmark(Description = "FACTORY: Result.Ok(data)")]
	[BenchmarkCategory("Factory")]
	public IReturn<string> Factory_OkT() => Result.Ok(_sampleData);

	[Benchmark(Description = "FACTORY: Result.Ok(data, msg)")]
	[BenchmarkCategory("Factory")]
	public IReturn<string> Factory_OkT_Msg() => Result.Ok(_sampleData, "message");

	[Benchmark(Description = "FACTORY: Result.Fail(msg)")]
	[BenchmarkCategory("Factory")]
	public IReturn Factory_Fail() => Result.Fail("error");

	[Benchmark(Description = "FACTORY: Result.Fail<T>(msg)")]
	[BenchmarkCategory("Factory")]
	public IReturn<string> Factory_FailT() => Result.Fail<string>("error");

	[Benchmark(Description = "NEW: new SuccessReturn() (comparison)")]
	[BenchmarkCategory("Factory")]
	public IReturn New_SuccessReturn_Compare() => new SuccessReturn();

	[Benchmark(Description = "NEW: new SuccessReturn<T>(data) (comparison)")]
	[BenchmarkCategory("Factory")]
	public IReturn<string> New_SuccessReturnT_Compare() => new SuccessReturn<string>(_sampleData);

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
	// 11. EXTENSION METHODS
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
}

/// <summary>
/// [TR] Benchmark yapılandırması. Sonuçlar Markdown, CSV ve HTML formatında kaydedilir.
/// <para></para>
/// [EN] Benchmark configuration. Results are saved in Markdown, CSV, and HTML formats.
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
