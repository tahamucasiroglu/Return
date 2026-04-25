using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Exporters.Csv;
using BenchmarkDotNet.Jobs;
using Return.Abstract;
using Return.Caching;
using Return.Concrete;
using Return.Models;

namespace ReturnBenchmarks;

/// <summary>
/// [TR] Return kütüphanesi performans benchmark'ları.
/// Her senaryo ayrı ölçülür: nesne oluşturma, property erişimi, cache karşılaştırması.
/// <para></para>
/// [EN] Performance benchmarks for the Return library.
/// Each scenario is measured separately: object creation, property access, cache comparison.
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
	// 1. NESNE OLUŞTURMA / OBJECT CREATION
	// ============================================================

	[Benchmark(Description = "SuccessReturn (parametresiz)")]
	[BenchmarkCategory("Creation")]
	public SuccessReturn SuccessReturn_Empty() => new();

	[Benchmark(Description = "SuccessReturn (mesaj)")]
	[BenchmarkCategory("Creation")]
	public SuccessReturn SuccessReturn_WithMessage() => new("İşlem başarılı");

	[Benchmark(Description = "SuccessReturn (exception)")]
	[BenchmarkCategory("Creation")]
	public SuccessReturn SuccessReturn_WithException() => new(_sampleException);

	[Benchmark(Description = "ErrorReturn (parametresiz)")]
	[BenchmarkCategory("Creation")]
	public ErrorReturn ErrorReturn_Empty() => new();

	[Benchmark(Description = "ErrorReturn (mesaj)")]
	[BenchmarkCategory("Creation")]
	public ErrorReturn ErrorReturn_WithMessage() => new("Bir hata oluştu");

	[Benchmark(Description = "ErrorReturn (mesaj + exception)")]
	[BenchmarkCategory("Creation")]
	public ErrorReturn ErrorReturn_WithMessageAndException() => new("Hata", _sampleException);

	[Benchmark(Description = "SuccessReturn<T> (data)")]
	[BenchmarkCategory("Creation")]
	public SuccessReturn<string> SuccessReturnT_WithData() => new(_sampleData);

	[Benchmark(Description = "SuccessReturn<T> (data + mesaj)")]
	[BenchmarkCategory("Creation")]
	public SuccessReturn<string> SuccessReturnT_WithDataAndMessage() => new(_sampleData, "İşlem başarılı");

	[Benchmark(Description = "SuccessReturn<T> (data + mesaj + exception)")]
	[BenchmarkCategory("Creation")]
	public SuccessReturn<string> SuccessReturnT_Full() => new(_sampleData, "İşlem başarılı", _sampleException);

	[Benchmark(Description = "ErrorReturn<T> (mesaj)")]
	[BenchmarkCategory("Creation")]
	public ErrorReturn<string> ErrorReturnT_WithMessage() => new("Hata oluştu");

	[Benchmark(Description = "ErrorReturn<T> (data + mesaj)")]
	[BenchmarkCategory("Creation")]
	public ErrorReturn<string> ErrorReturnT_WithDataAndMessage() => new(_sampleData, "Hata oluştu");

	[Benchmark(Description = "NullDataError<T> oluşturma")]
	[BenchmarkCategory("Creation")]
	public NullDataError<string> NullDataError_Creation() => new("Veri bulunamadı");

	[Benchmark(Description = "NullDataSuccess<T> oluşturma")]
	[BenchmarkCategory("Creation")]
	public NullDataSuccess<string> NullDataSuccess_Creation() => new("Veri yok");

	// ============================================================
	// 2. CACHE vs NEW / CACHED vs NEW INSTANCE
	// ============================================================

	[Benchmark(Description = "ReturnCache.Success (cached)")]
	[BenchmarkCategory("Cache")]
	public SuccessReturn Cache_Success() => ReturnCache.Success;

	[Benchmark(Description = "new SuccessReturn() (yeni)")]
	[BenchmarkCategory("Cache")]
	public SuccessReturn New_Success() => new();

	[Benchmark(Description = "ReturnCache.Error (cached)")]
	[BenchmarkCategory("Cache")]
	public ErrorReturn Cache_Error() => ReturnCache.Error;

	[Benchmark(Description = "new ErrorReturn() (yeni)")]
	[BenchmarkCategory("Cache")]
	public ErrorReturn New_Error() => new();

	// ============================================================
	// 3. PROPERTY ERİŞİMİ / PROPERTY ACCESS
	// ============================================================

	[Benchmark(Description = "Status property okuma")]
	[BenchmarkCategory("Property")]
	public bool Read_Status() => _cachedSuccess.Status;

	[Benchmark(Description = "Data property okuma")]
	[BenchmarkCategory("Property")]
	public string? Read_Data() => _cachedSuccess.Data;

	[Benchmark(Description = "IsDataNull property")]
	[BenchmarkCategory("Property")]
	public bool Read_IsDataNull() => _cachedSuccess.IsDataNull;

	[Benchmark(Description = "IsDataNotNull property")]
	[BenchmarkCategory("Property")]
	public bool Read_IsDataNotNull() => _cachedSuccess.IsDataNotNull;

	[Benchmark(Description = "CheckStatusAndData property")]
	[BenchmarkCategory("Property")]
	public bool Read_CheckStatusAndData() => _cachedSuccess.CheckStatusAndData;

	[Benchmark(Description = "Message property okuma (error)")]
	[BenchmarkCategory("Property")]
	public string? Read_ErrorMessage() => _cachedError.Message;

	// ============================================================
	// 4. RECORD EQUALITY / RECORD EŞİTLİK KARŞILAŞTIRMA
	// ============================================================

	[Benchmark(Description = "Record Equals (aynı değer)")]
	[BenchmarkCategory("Equality")]
	public bool Record_Equals_Same()
	{
		var a = new SuccessReturn<string>(_sampleData);
		var b = new SuccessReturn<string>(_sampleData);
		return a.Equals(b);
	}

	[Benchmark(Description = "Record Equals (farklı değer)")]
	[BenchmarkCategory("Equality")]
	public bool Record_Equals_Different()
	{
		var a = new SuccessReturn<string>(_sampleData);
		var b = new SuccessReturn<string>("Farklı veri");
		return a.Equals(b);
	}

	[Benchmark(Description = "Record GetHashCode")]
	[BenchmarkCategory("Equality")]
	public int Record_GetHashCode() => _cachedSuccess.GetHashCode();

	// ============================================================
	// 5. TOSTRING / METİN TEMSİLİ
	// ============================================================

	[Benchmark(Description = "Record ToString (success)")]
	[BenchmarkCategory("ToString")]
	public string Record_ToString_Success() => _cachedSuccess.ToString()!;

	[Benchmark(Description = "Record ToString (error)")]
	[BenchmarkCategory("ToString")]
	public string Record_ToString_Error() => _cachedError.ToString()!;

	// ============================================================
	// 6. INTERFACE CASTING / ARAYÜZ DÖNÜŞÜMÜ
	// ============================================================

	[Benchmark(Description = "IReturn'a cast (boxing)")]
	[BenchmarkCategory("Casting")]
	public IReturn Cast_To_IReturn() => new SuccessReturn<string>(_sampleData);

	[Benchmark(Description = "IReturn<T>'ye cast")]
	[BenchmarkCategory("Casting")]
	public IReturn<string> Cast_To_IReturnT() => new SuccessReturn<string>(_sampleData);

	// ============================================================
	// 7. NULL DATA KONTROLÜ / NULL DATA CHECKS
	// ============================================================

	[Benchmark(Description = "Null data ile IsDataNull")]
	[BenchmarkCategory("NullCheck")]
	public bool NullData_IsDataNull()
	{
		var result = new SuccessReturn<string>((string?)null);
		return result.IsDataNull;
	}

	[Benchmark(Description = "Null data ile IsDataNotNull")]
	[BenchmarkCategory("NullCheck")]
	public bool NullData_IsDataNotNull()
	{
		var result = new SuccessReturn<string>((string?)null);
		return result.IsDataNotNull;
	}

	[Benchmark(Description = "Null data ile CheckStatusAndData")]
	[BenchmarkCategory("NullCheck")]
	public bool NullData_CheckStatusAndData()
	{
		var result = new SuccessReturn<string>((string?)null);
		return result.CheckStatusAndData;
	}
}

/// <summary>
/// [TR] Benchmark yapılandırması. Sonuçlar Markdown ve CSV formatında kaydedilir.
/// <para></para>
/// [EN] Benchmark configuration. Results are saved in Markdown and CSV formats.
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
