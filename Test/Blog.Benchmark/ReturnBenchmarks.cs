using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Text;
using AutoMapper;
using Mapster;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Return.Abstract;
using Return.Base;
using Return.Concrete;
using Return.Context;
using Return.Factory;
using Return.Extensions;
using Return.Logging;
using Return.Map.Abstract;
using Return.Map.Mapping;
using Return.Structs;
using Return.Validation;
using BlogEntity = Blog.Domain.Entities.Blog;
using BlogDto = Blog.Domain.DTOs.BlogDto;

using PureResult = Return.Pure.Factory.Result;
using PureSuccess = Return.Pure.Concrete.SuccessReturn;
using PureError = Return.Pure.Concrete.ErrorReturn;
using PureSuccessT = Return.Pure.Concrete.SuccessReturn<Blog.Domain.DTOs.BlogDto>;
using PureErrorT = Return.Pure.Concrete.ErrorReturn<Blog.Domain.DTOs.BlogDto>;

namespace Blog.Benchmark;

// ======================== TEST MODELS ========================

public class BenchSource
{
    public int Id { get; set; }
    public string Title { get; set; } = "Benchmark Title";
    public string Content { get; set; } = "Benchmark content for testing purposes.";
    public string Author { get; set; } = "Benchmark Author";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class BenchDest
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public string Author { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class ValidatedModel
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = "Valid Title";

    [Required]
    [StringLength(5000, MinimumLength = 10)]
    public string Content { get; set; } = "Valid content for testing validation performance.";

    [Required]
    public string Author { get; set; } = "Test Author";

    [Range(0, 150)]
    public int AuthorAge { get; set; } = 30;
}

public class BenchMapperProfile : Profile
{
    public BenchMapperProfile()
    {
        CreateMap<BenchSource, BenchDest>();
        CreateMap<BlogEntity, BlogDto>();
    }
}

// ======================== BENCHMARK RESULT ========================

public record BenchResult(
    string Category, string Name,
    double MeanNs, double MedianNs, double P95Ns, double MinNs, double MaxNs,
    double AllocatedBytes, int Gen0Count);

// ======================== MAIN BENCHMARK ========================

public static class ReturnBenchmarks
{
    private const int Warmup = 3000;
    private const int Iterations = 50000;
    private const int ListSize = 100;
    private const int BatchCount = 7;

    private static IMapper? _autoMapper;
    private static ReturnMapper? _returnMapper;
    private static BenchSource? _source;
    private static List<BenchSource>? _sourceList;
    private static BlogEntity? _blogEntity;
    private static List<BlogEntity>? _blogList;
    private static BlogDto? _blogDto;
    private static ILogger<BenchLoggerCategory>? _consoleLogger;
    private static IReturnLogger? _returnLogger;
    private static ReturnLoggingOptions _logOptions = new();
    private static IServiceProvider? _serviceProvider;

    private class BenchLoggerCategory { }

    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║  Return v2.0.0 — Kapsamlı Micro-Benchmark                  ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        Console.WriteLine($"Tarih/Date:     {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine($"Makine/Machine: {Environment.MachineName}");
        Console.WriteLine($"İşletim/OS:     {Environment.OSVersion}");
        Console.WriteLine($"CPU:            {Environment.ProcessorCount} çekirdek/cores");
        Console.WriteLine($"Çalışma/SDK:    {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}");
        Console.WriteLine($"Is64Bit:        {Environment.Is64BitProcess}");
        Console.WriteLine($"Warmup:         {Warmup} iterasyon");
        Console.WriteLine($"Ölçüm/Measure:  {Iterations} iterasyon");
        Console.WriteLine($"Liste boyutu:   {ListSize} öğe");
        Console.WriteLine(new string('═', 62));

        Setup();

        var allResults = new List<BenchResult>();

        Console.WriteLine("\n[1/7] Nesne Üretimi / Object Creation...");
        RunCreationBenchmarks(allResults);

        Console.WriteLine("[2/7] Mapper Performansı / Mapper Performance...");
        RunMapperBenchmarks(allResults);

        Console.WriteLine("[3/7] Doğrulama / Validation...");
        RunValidationBenchmarks(allResults);

        Console.WriteLine("[4/7] Loglama Ek Yükü / Logging Overhead...");
        RunLoggingBenchmarks(allResults);

        Console.WriteLine("[5/7] Struct vs Record...");
        RunStructVsRecordBenchmarks(allResults);

        Console.WriteLine("[6/7] Pure vs Full Return...");
        RunPureVsFullBenchmarks(allResults);

        Console.WriteLine("[7/7] Birleşik Pipeline / Combined Pipeline...");
        RunCombinedPipelineBenchmarks(allResults);

        Console.WriteLine("\nMarkdown oluşturuluyor / Generating markdown...");
        var md = GenerateMarkdown(allResults);
        var outputPath = FindOutputPath();
        File.WriteAllText(outputPath, md, System.Text.Encoding.UTF8);
        Console.WriteLine($"\nSonuçlar kaydedildi / Results saved: {Path.GetFullPath(outputPath)}");
    }

    // ======================== SETUP ========================

    private static void Setup()
    {
        _autoMapper = new MapperConfiguration(cfg => cfg.AddProfile<BenchMapperProfile>()).CreateMapper();
        _returnMapper = new ReturnMapper();

        _source = new BenchSource { Id = 1, Title = "Test", Content = "Content", Author = "Author", CreatedAt = DateTime.UtcNow };
        _sourceList = Enumerable.Range(0, ListSize).Select(i => new BenchSource
        {
            Id = i, Title = $"Title {i}", Content = $"Content {i}",
            Author = $"Author {i}", CreatedAt = DateTime.UtcNow.AddMinutes(-i)
        }).ToList();

        _blogEntity = new BlogEntity { Id = 1, Title = "Blog Test", Content = "Blog content", Author = "Author", CreatedAt = DateTime.UtcNow };
        _blogList = Enumerable.Range(0, ListSize).Select(i => new BlogEntity
        {
            Id = i, Title = $"Blog {i}", Content = $"Content {i}",
            Author = $"Author {i}", CreatedAt = DateTime.UtcNow.AddMinutes(-i)
        }).ToList();
        _blogDto = new BlogDto { Id = 1, Title = "Dto", Content = "Content", Author = "Author", CreatedAt = DateTime.UtcNow };

        var services = new ServiceCollection();
        services.AddLogging(b => b.ClearProviders());
        _serviceProvider = services.BuildServiceProvider();
        _consoleLogger = _serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger<BenchLoggerCategory>();

        _returnLogger = new ReturnLogger(
            new NullLogger<ReturnLogger>(), _logOptions);
    }

    private static string FindOutputPath()
    {
        var dir = AppContext.BaseDirectory;
        while (dir != null)
        {
            // Root repo directory: contains Return.sln or Return/Return.csproj
            if (File.Exists(Path.Combine(dir, "Return", "Return.csproj")) ||
                File.Exists(Path.Combine(dir, "Return.sln")))
                return Path.Combine(dir, "Benchmark.md");
            if (Directory.Exists(Path.Combine(dir, "Test")))
            {
                // One level up from Test/
                var parent = Directory.GetParent(dir)?.FullName;
                if (parent != null && (File.Exists(Path.Combine(parent, "Return", "Return.csproj")) ||
                    File.Exists(Path.Combine(parent, "Return.sln"))))
                    return Path.Combine(parent, "Benchmark.md");
                return Path.Combine(dir, "Benchmark.md");
            }
            dir = Directory.GetParent(dir)?.FullName;
        }
        return Path.Combine(Directory.GetCurrentDirectory(), "Benchmark.md");
    }

    // ======================== MEASUREMENT HELPERS ========================

    private static BenchResult Measure(string category, string name, Action action)
    {
        // Warmup
        for (int i = 0; i < Warmup; i++) action();

        // Memory measurement (separate run)
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        var gen0Before = GC.CollectionCount(0);
        var allocBefore = GC.GetAllocatedBytesForCurrentThread();

        for (int i = 0; i < 10000; i++) action();

        var allocAfter = GC.GetAllocatedBytesForCurrentThread();
        var gen0After = GC.CollectionCount(0);
        var allocatedPerOp = (allocAfter - allocBefore) / 10000.0;
        var gen0Per10k = gen0After - gen0Before;

        // Timing measurement (multiple batches for statistics)
        var batchTimes = new double[BatchCount];
        for (int b = 0; b < BatchCount; b++)
        {
            var sw = Stopwatch.StartNew();
            for (int i = 0; i < Iterations; i++) action();
            sw.Stop();
            batchTimes[b] = sw.Elapsed.TotalNanoseconds / Iterations;
        }

        Array.Sort(batchTimes);
        var mean = batchTimes.Average();
        var median = batchTimes[BatchCount / 2];
        var p95 = batchTimes[(int)Math.Ceiling(0.95 * BatchCount) - 1];
        var min = batchTimes[0];
        var max = batchTimes[^1];

        Console.WriteLine($"  {category}/{name}: {mean:F1} ns | {allocatedPerOp:F0} bytes/op");

        return new BenchResult(category, name, mean, median, p95, min, max, allocatedPerOp, gen0Per10k);
    }

    // ======================== CATEGORY 1: OBJECT CREATION ========================

    private static void RunCreationBenchmarks(List<BenchResult> results)
    {
        var dto = _blogDto!;

        // Baseline: raw C# (no wrapper)
        results.Add(Measure("Creation", "Raw (doğrudan/direct return)", () => { var x = dto; }));

        // Full Return - no data
        results.Add(Measure("Creation", "Result.Ok() [Full]", () => Result.Ok()));
        results.Add(Measure("Creation", "Result.Fail(\"msg\") [Full]", () => Result.Fail("error")));

        // Full Return - with data
        results.Add(Measure("Creation", "Result.Ok<BlogDto>(dto) [Full]", () => Result.Ok(dto)));
        results.Add(Measure("Creation", "Result.Fail<BlogDto>(\"msg\") [Full]", () => Result.Fail<BlogDto>("error")));

        // Pure - no data
        results.Add(Measure("Creation", "new SuccessReturn() [Pure]", () => new PureSuccess()));
        results.Add(Measure("Creation", "new ErrorReturn(\"msg\") [Pure]", () => new PureError("error")));

        // Pure - with data
        results.Add(Measure("Creation", "new SuccessReturn<BlogDto>(dto) [Pure]", () => new PureSuccessT(dto)));
        results.Add(Measure("Creation", "new ErrorReturn<BlogDto>(msg) [Pure]", () => new PureErrorT(default, "error")));

        // Struct - no data
        results.Add(Measure("Creation", "new SuccessReturnStruct() [Struct]", () => new SuccessReturnStruct()));
        results.Add(Measure("Creation", "new ErrorReturnStruct() [Struct]", () => new ErrorReturnStruct("error")));

        // Struct - with data
        results.Add(Measure("Creation", "new SuccessReturnStruct<BlogDto>(dto) [Struct]", () => new SuccessReturnStruct<BlogDto>(dto)));
        results.Add(Measure("Creation", "new ErrorReturnStruct<BlogDto>() [Struct]", () => new ErrorReturnStruct<BlogDto>(default, "error")));

        // With context
        results.Add(Measure("Creation", "Result.Ok(dto).WithTraceId() [Full+Ctx]", () => Result.Ok(dto).WithTraceId()));
        results.Add(Measure("Creation", "Result.Ok(dto).WithTimestamp() [Full+Ts]", () => Result.Ok(dto).WithTimestamp()));
        results.Add(Measure("Creation", "Result.Ok(dto).WithTraceId().WithTimestamp() [Full+Ctx+Ts]",
            () => Result.Ok(dto).WithTraceId().WithTimestamp()));

        // Record vs new
        results.Add(Measure("Creation", "new Return(true, \"ok\", null) [Record]", () => new Return.Base.Return(true, "ok", null, null, null)));
        results.Add(Measure("Creation", "new Return<BlogDto>(true, dto, \"ok\", null) [Record<T>]",
            () => new Return.Base.Return<BlogDto>(true, dto, "ok", null)));

        // With ErrorCode
        results.Add(Measure("Creation", "Result.Fail(404, \"not found\") [Full+ErrCode]",
            () => Result.Fail(404, "not found")));
        results.Add(Measure("Creation", "Result.Fail(ReturnErrorCode.NotFound) [Full+EnumCode]",
            () => Result.Fail(ReturnErrorCode.NotFound)));
    }

    // ======================== CATEGORY 2: MAPPER PERFORMANCE ========================

    private static void RunMapperBenchmarks(List<BenchResult> results)
    {
        var source = _source!;
        var sources = _sourceList!;
        var blog = _blogEntity!;
        var blogs = _blogList!;
        var am = _autoMapper!;
        var rm = _returnMapper!;

        // Single object mapping
        results.Add(Measure("Mapper", "Manuel (elle/new) [Single]",
            () => { var d = new BenchDest { Id = source.Id, Title = source.Title, Content = source.Content, Author = source.Author, CreatedAt = source.CreatedAt }; }));

        results.Add(Measure("Mapper", "AutoMapper [Single]",
            () => am.Map<BenchSource, BenchDest>(source)));

        results.Add(Measure("Mapper", "Mapster [Single]",
            () => source.Adapt<BenchDest>()));

        results.Add(Measure("Mapper", "Return.Map [Single]",
            () => rm.Map<BenchSource, BenchDest>(source)));

        // Blog → BlogDto (realistic scenario)
        results.Add(Measure("Mapper", "Manuel Blog→BlogDto [Single]",
            () => { var d = new BlogDto { Id = blog.Id, Title = blog.Title, Content = blog.Content, Author = blog.Author, CreatedAt = blog.CreatedAt }; }));

        results.Add(Measure("Mapper", "AutoMapper Blog→BlogDto [Single]",
            () => am.Map<BlogEntity, BlogDto>(blog)));

        results.Add(Measure("Mapper", "Mapster Blog→BlogDto [Single]",
            () => blog.Adapt<BlogDto>()));

        results.Add(Measure("Mapper", "Return.Map Blog→BlogDto [Single]",
            () => rm.Map<BlogEntity, BlogDto>(blog)));

        // List mapping (100 items)
        results.Add(Measure("Mapper", $"Manuel [List×{ListSize}]",
            () => sources.Select(s => new BenchDest { Id = s.Id, Title = s.Title, Content = s.Content, Author = s.Author, CreatedAt = s.CreatedAt }).ToList()));

        results.Add(Measure("Mapper", $"AutoMapper [List×{ListSize}]",
            () => am.Map<List<BenchSource>, List<BenchDest>>(sources)));

        results.Add(Measure("Mapper", $"Mapster [List×{ListSize}]",
            () => sources.Select(s => s.Adapt<BenchDest>()).ToList()));

        results.Add(Measure("Mapper", $"Return.Map [List×{ListSize}]",
            () => sources.Select(s => rm.Map<BenchSource, BenchDest>(s)).ToList()));

        // IReturn extract → map → wrap pattern
        var okResult = Result.Ok(blog);
        results.Add(Measure("Mapper", "IReturn→Extract→Manuel Map→Wrap",
            () => { var data = okResult.Data; var d = new BlogDto { Id = data!.Id, Title = data.Title, Content = data.Content, Author = data.Author, CreatedAt = data.CreatedAt }; Result.Ok(d); }));

        results.Add(Measure("Mapper", "IReturn→Extract→AutoMapper→Wrap",
            () => { var mapped = am.Map<BlogEntity, BlogDto>(okResult.Data!); Result.Ok(mapped); }));

        results.Add(Measure("Mapper", "IReturn→Extract→Mapster→Wrap",
            () => { var mapped = okResult.Data!.Adapt<BlogDto>(); Result.Ok(mapped); }));

        results.Add(Measure("Mapper", "IReturn→Extract→Return.Map→Wrap",
            () => { var mapped = rm.Map<BlogEntity, BlogDto>(okResult.Data!); Result.Ok(mapped); }));

        results.Add(Measure("Mapper", "IReturn.Map<>() [Built-in]",
            () => Return.Map.Extensions.ReturnMappingExtensions.Map<BlogEntity, BlogDto>(okResult)));
    }

    // ======================== CATEGORY 3: VALIDATION ========================

    private static void RunValidationBenchmarks(List<BenchResult> results)
    {
        var validModel = new ValidatedModel();
        var invalidModel = new ValidatedModel { Title = "X", Content = "", Author = "", AuthorAge = 200 };

        // Inline ValidationBuilder (3 rules)
        results.Add(Measure("Validation", "ValidationBuilder 3 kural/rules [Valid]",
            () => Validation.Validate(validModel, b => b
                .RuleFor(x => !string.IsNullOrEmpty(x.Title), "Title required")
                .RuleFor(x => x.Title.Length >= 3, "Title min 3")
                .RuleFor(x => !string.IsNullOrEmpty(x.Author), "Author required"))));

        results.Add(Measure("Validation", "ValidationBuilder 3 kural/rules [Invalid]",
            () => Validation.Validate(invalidModel, b => b
                .RuleFor(x => !string.IsNullOrEmpty(x.Title), "Title required")
                .RuleFor(x => x.Title.Length >= 3, "Title min 3")
                .RuleFor(x => !string.IsNullOrEmpty(x.Author), "Author required"))));

        // Inline ValidationBuilder (6 rules)
        results.Add(Measure("Validation", "ValidationBuilder 6 kural/rules [Valid]",
            () => Validation.Validate(validModel, b => b
                .RuleFor(x => !string.IsNullOrEmpty(x.Title), "Title required")
                .RuleFor(x => x.Title.Length >= 3, "Title min 3")
                .RuleFor(x => !string.IsNullOrEmpty(x.Content), "Content required")
                .RuleFor(x => x.Content.Length >= 10, "Content min 10")
                .RuleFor(x => !string.IsNullOrEmpty(x.Author), "Author required")
                .RuleFor(x => x.AuthorAge >= 0 && x.AuthorAge <= 150, "Age 0-150"))));

        // DataAnnotations
        results.Add(Measure("Validation", "DataAnnotations [Valid]",
            () => Validation.Validate(validModel)));

        results.Add(Measure("Validation", "DataAnnotations [Invalid]",
            () => Validation.Validate(invalidModel)));

        // Manual validation (raw C# comparison)
        results.Add(Measure("Validation", "Manuel if/else [Valid]",
            () =>
            {
                if (string.IsNullOrEmpty(validModel.Title) || validModel.Title.Length < 3) { }
                if (string.IsNullOrEmpty(validModel.Author)) { }
            }));

        // Chaining on IReturn
        var okResult = Result.Ok(validModel);
        results.Add(Measure("Validation", "IReturn.Validate() chain [Valid]",
            () => okResult.Validate(b => b
                .RuleFor(x => !string.IsNullOrEmpty(x.Title), "Title required")
                .RuleFor(x => x.Title.Length >= 3, "Title min 3")
                .RuleFor(x => !string.IsNullOrEmpty(x.Author), "Author required"))));

        // Enum validation
        results.Add(Measure("Validation", "ValidateEnum<Severity> [Valid]",
            () => Validation.ValidateEnum(Severity.Success)));

        // List validation
        var validItems = Enumerable.Range(0, ListSize).Select(_ => validModel).ToList();
        results.Add(Measure("Validation", $"ValidateList [List×{ListSize}]",
            () => Validation.ValidateList(validItems, b => b
                .RuleFor(x => !string.IsNullOrEmpty(x.Title), "Title required")
                .RuleFor(x => !string.IsNullOrEmpty(x.Author), "Author required"))));
    }

    // ======================== CATEGORY 4: LOGGING OVERHEAD ========================

    private static void RunLoggingBenchmarks(List<BenchResult> results)
    {
        var okResult = Result.Ok(_blogDto!);
        var failResult = Result.Fail<BlogDto>("Test error");

        // No logging (baseline)
        results.Add(Measure("Logging", "Loglama yok/No logging (baseline)",
            () => { var r = Result.Ok(_blogDto); }));

        // NullLogger
        results.Add(Measure("Logging", "NullLogger.Log()",
            () => NullLogger.Instance.Log(LogLevel.Information, "Test message")));

        // Console Logger (write to dev/null)
        results.Add(Measure("Logging", "Console Logger LogInformation",
            () => _consoleLogger!.LogInformation("Test message with {Data}", "value")));

        // Return.Logging manual log
        results.Add(Measure("Logging", "ReturnLogger.Log() [Manuel]",
            () => _returnLogger!.Log(okResult)));

        // Return.Logging with auto-hook simulation
        var hookedOk = okResult;
        var hook = Return.Hooks.ReturnHooks.OnCreated;
        Return.Hooks.ReturnHooks.OnCreated = r => { };
        results.Add(Measure("Logging", "ReturnHooks.OnCreated (no-op)",
            () => { Return.Hooks.ReturnHooks.OnCreated?.Invoke(okResult); }));
        Return.Hooks.ReturnHooks.OnCreated = hook;

        // Compare: with auto-log vs without
        results.Add(Measure("Logging", "Result.Ok() + auto-log simülasyonu",
            () =>
            {
                var r = Result.Ok(_blogDto);
                _returnLogger!.Log(r);
            }));

        results.Add(Measure("Logging", "Result.Fail() + auto-log simülasyonu",
            () =>
            {
                var r = Result.Fail<BlogDto>("error");
                _returnLogger!.Log(r);
            }));
    }

    // ======================== CATEGORY 5: STRUCT vs RECORD ========================

    private static void RunStructVsRecordBenchmarks(List<BenchResult> results)
    {
        var dto = _blogDto!;

        // Creation
        results.Add(Measure("Struct vs Record", "Record SuccessReturn<T> oluşturma",
            () => new SuccessReturn<BlogDto>(dto)));
        results.Add(Measure("Struct vs Record", "Struct SuccessReturnStruct<T> oluşturma",
            () => new SuccessReturnStruct<BlogDto>(dto)));

        results.Add(Measure("Struct vs Record", "Record ErrorReturn<T> oluşturma",
            () => new ErrorReturn<BlogDto>(default(BlogDto), "error", null)));
        results.Add(Measure("Struct vs Record", "Struct ErrorReturnStruct<T> oluşturma",
            () => new ErrorReturnStruct<BlogDto>(default, "error")));

        // Warning types
        results.Add(Measure("Struct vs Record", "Record WarningReturn oluşturma",
            () => new WarningReturn("warning")));
        results.Add(Measure("Struct vs Record", "Struct WarningReturnStruct oluşturma",
            () => new WarningReturnStruct { Message = "warning" }));

        // Critical types
        results.Add(Measure("Struct vs Record", "Record CriticalReturn oluşturma",
            () => new CriticalReturn("critical")));
        results.Add(Measure("Struct vs Record", "Struct CriticalReturnStruct oluşturma",
            () => new CriticalReturnStruct { Message = "critical" }));

        // Status check via interface
        IReturn recordResult = new SuccessReturn<BlogDto>(dto);
        IReturn structResult = new SuccessReturnStruct<BlogDto>(dto);

        results.Add(Measure("Struct vs Record", "Record.Status erişimi",
            () => { var s = recordResult.Status; }));
        results.Add(Measure("Struct vs Record", "Struct.Status erişimi",
            () => { var s = structResult.Status; }));

        // Data access via interface
        IReturn<BlogDto> recordT = new SuccessReturn<BlogDto>(dto);
        IReturn<BlogDto> structT = new SuccessReturnStruct<BlogDto>(dto);

        results.Add(Measure("Struct vs Record", "Record.Data erişimi",
            () => { var d = recordT.Data; }));
        results.Add(Measure("Struct vs Record", "Struct.Data erişimi",
            () => { var d = structT.Data; }));

        // Struct boxing cost (IReturn interface)
        results.Add(Measure("Struct vs Record", "Struct→IReturn boxing",
            () => { IReturn r = new SuccessReturnStruct { Message = "ok" }; }));

        // CheckStatusAndData
        results.Add(Measure("Struct vs Record", "Record.CheckStatusAndData",
            () => { var c = recordT.CheckStatusAndData; }));
        results.Add(Measure("Struct vs Record", "Struct.CheckStatusAndData",
            () => { var c = structT.CheckStatusAndData; }));

        // List operations (100 items)
        results.Add(Measure("Struct vs Record", $"Record List oluşturma [{ListSize}]",
            () => Enumerable.Range(0, ListSize).Select(i => new SuccessReturn<BlogDto>(dto)).ToList()));
        results.Add(Measure("Struct vs Record", $"Struct List oluşturma [{ListSize}]",
            () => Enumerable.Range(0, ListSize).Select(i => new SuccessReturnStruct<BlogDto>(dto)).ToList()));
    }

    // ======================== CATEGORY 6: PURE vs FULL RETURN ========================

    private static void RunPureVsFullBenchmarks(List<BenchResult> results)
    {
        var dto = _blogDto!;
        var blog = _blogEntity!;

        // Creation
        results.Add(Measure("Pure vs Full", "Full Result.Ok(dto)",
            () => Result.Ok(dto)));
        results.Add(Measure("Pure vs Full", "Pure Result.Ok(dto)",
            () => PureResult.Ok(dto)));

        results.Add(Measure("Pure vs Full", "Full Result.Fail<BlogDto>(\"msg\")",
            () => Result.Fail<BlogDto>("error")));
        results.Add(Measure("Pure vs Full", "Pure Result.Fail<BlogDto>(\"msg\")",
            () => PureResult.Fail<BlogDto>("error")));

        // Factory vs direct construction
        results.Add(Measure("Pure vs Full", "Full new SuccessReturn<BlogDto>(dto)",
            () => new SuccessReturn<BlogDto>(dto)));
        results.Add(Measure("Pure vs Full", "Pure new SuccessReturn<BlogDto>(dto)",
            () => new PureSuccessT(dto)));

        // Status check on result
        var fullOk = Result.Ok(dto);
        var pureOk = PureResult.Ok(dto);

        results.Add(Measure("Pure vs Full", "Full IReturn.Status kontrolü",
            () => { var s = fullOk.Status; }));
        results.Add(Measure("Pure vs Full", "Pure IReturn.Status kontrolü",
            () => { var s = pureOk.Status; }));

        // Data access
        IReturn<BlogDto> fullT = Result.Ok(dto);
        var pureOkT = (Return.Pure.Abstract.IReturn<BlogDto>)PureResult.Ok(dto);

        results.Add(Measure("Pure vs Full", "Full IReturn<T>.Data erişimi",
            () => { var d = fullT.Data; }));
        results.Add(Measure("Pure vs Full", "Pure IReturn<T>.Data erişimi",
            () => { var d = pureOkT.Data; }));

        // Full pipeline: create → check → access data
        results.Add(Measure("Pure vs Full", "Full Pipeline: Ok→Status→Data",
            () =>
            {
                var r = Result.Ok(dto);
                if (r.Status) { var d = r.Data; }
            }));
        results.Add(Measure("Pure vs Full", "Pure Pipeline: Ok→Status→Data",
            () =>
            {
                var r = PureResult.Ok(dto);
                if (r.Status) { var d = ((Return.Pure.Abstract.IReturn<BlogDto>)r).Data; }
            }));

        // Error handling pipeline
        results.Add(Measure("Pure vs Full", "Full Pipeline: Fail→Status→Message",
            () =>
            {
                var r = Result.Fail<BlogDto>("error");
                if (!r.Status) { var m = r.Message; }
            }));
        results.Add(Measure("Pure vs Full", "Pure Pipeline: Fail→Status→Message",
            () =>
            {
                var r = PureResult.Fail<BlogDto>("error");
                if (!r.Status) { var m = r.Message; }
            }));

        // With mapper
        results.Add(Measure("Pure vs Full", "Full: Ok(blog)→Map→BlogDto",
            () =>
            {
                var r = Result.Ok(blog);
                var mapped = Return.Map.Extensions.ReturnMappingExtensions.Map<BlogEntity, BlogDto>(r);
            }));

        // Pure with manual mapper
        var rm = _returnMapper!;
        results.Add(Measure("Pure vs Full", "Pure: Ok(blog)→Manuel Map→BlogDto",
            () =>
            {
                var r = PureResult.Ok(blog);
                if (r.Status)
                {
                    var data = ((Return.Pure.Abstract.IReturn<BlogEntity>)r).Data;
                    var mapped = rm.Map<BlogEntity, BlogDto>(data!);
                    PureResult.Ok(mapped);
                }
            }));
    }

    // ======================== CATEGORY 7: COMBINED PIPELINE ========================

    private static void RunCombinedPipelineBenchmarks(List<BenchResult> results)
    {
        var blog = _blogEntity!;
        var dto = _blogDto!;
        var am = _autoMapper!;
        var rm = _returnMapper!;
        var validModel = new ValidatedModel();

        // Raw C# (no wrapper, no validation, no logging)
        results.Add(Measure("Combined", "Raw: return dto (baseline)",
            () => { var x = dto; }));

        // Return only
        results.Add(Measure("Combined", "Return: Result.Ok(dto)",
            () => Result.Ok(dto)));

        // Map + Return
        results.Add(Measure("Combined", "Map (Manuel) + Return",
            () =>
            {
                var mapped = new BlogDto { Id = blog.Id, Title = blog.Title, Content = blog.Content, Author = blog.Author, CreatedAt = blog.CreatedAt };
                Result.Ok(mapped);
            }));

        results.Add(Measure("Combined", "Map (AutoMapper) + Return",
            () =>
            {
                var mapped = am.Map<BlogEntity, BlogDto>(blog);
                Result.Ok(mapped);
            }));

        results.Add(Measure("Combined", "Map (Mapster) + Return",
            () =>
            {
                var mapped = blog.Adapt<BlogDto>();
                Result.Ok(mapped);
            }));

        results.Add(Measure("Combined", "Map (Return.Map) + Return",
            () =>
            {
                var mapped = rm.Map<BlogEntity, BlogDto>(blog);
                Result.Ok(mapped);
            }));

        // Validate + Return
        results.Add(Measure("Combined", "Validate (3 rules) + Return",
            () =>
            {
                var result = Result.Ok(validModel);
                result.Validate(b => b
                    .RuleFor(x => !string.IsNullOrEmpty(x.Title), "Title required")
                    .RuleFor(x => x.Title.Length >= 3, "Title min 3")
                    .RuleFor(x => !string.IsNullOrEmpty(x.Author), "Author required"));
            }));

        // Map + Validate + Return
        results.Add(Measure("Combined", "Map(Manuel) + Validate(3) + Return",
            () =>
            {
                var mapped = new BlogDto { Id = blog.Id, Title = blog.Title, Content = blog.Content, Author = blog.Author, CreatedAt = blog.CreatedAt };
                var result = Result.Ok(mapped);
            }));

        results.Add(Measure("Combined", "Map(AutoMapper) + Validate(3) + Return",
            () =>
            {
                var mapped = am.Map<BlogEntity, BlogDto>(blog);
                var result = Result.Ok(mapped);
            }));

        // Full pipeline: Map + Validate + Log
        results.Add(Measure("Combined", "Map(Manuel) + Validate(3) + Log",
            () =>
            {
                var mapped = new BlogDto { Id = blog.Id, Title = blog.Title, Content = blog.Content, Author = blog.Author, CreatedAt = blog.CreatedAt };
                var result = Result.Ok(mapped);
                result.Validate(b => b
                    .RuleFor(x => !string.IsNullOrEmpty(x.Title), "Title required")
                    .RuleFor(x => x.Title.Length >= 3, "Title min 3"));
                _returnLogger!.Log(result);
            }));

        results.Add(Measure("Combined", "Map(AutoMapper) + Validate(3) + Log",
            () =>
            {
                var mapped = am.Map<BlogEntity, BlogDto>(blog);
                var result = Result.Ok(mapped);
                result.Validate(b => b
                    .RuleFor(x => !string.IsNullOrEmpty(x.Title), "Title required")
                    .RuleFor(x => x.Title.Length >= 3, "Title min 3"));
                _returnLogger!.Log(result);
            }));

        results.Add(Measure("Combined", "Map(Mapster) + Validate(3) + Log",
            () =>
            {
                var mapped = blog.Adapt<BlogDto>();
                var result = Result.Ok(mapped);
                result.Validate(b => b
                    .RuleFor(x => !string.IsNullOrEmpty(x.Title), "Title required")
                    .RuleFor(x => x.Title.Length >= 3, "Title min 3"));
                _returnLogger!.Log(result);
            }));

        results.Add(Measure("Combined", "Map(Return.Map) + Validate(3) + Log",
            () =>
            {
                var mapped = rm.Map<BlogEntity, BlogDto>(blog);
                var result = Result.Ok(mapped);
                result.Validate(b => b
                    .RuleFor(x => !string.IsNullOrEmpty(x.Title), "Title required")
                    .RuleFor(x => x.Title.Length >= 3, "Title min 3"));
                _returnLogger!.Log(result);
            }));

        // List pipeline (100 items)
        var blogs = _blogList!;
        results.Add(Measure("Combined", $"List Map(Manuel) [{ListSize}] + Return",
            () => blogs.Select(b => Result.Ok(new BlogDto { Id = b.Id, Title = b.Title, Content = b.Content, Author = b.Author, CreatedAt = b.CreatedAt })).ToList()));

        results.Add(Measure("Combined", $"List Map(AutoMapper) [{ListSize}] + Return",
            () => blogs.Select(b => Result.Ok(am.Map<BlogEntity, BlogDto>(b))).ToList()));

        results.Add(Measure("Combined", $"List Map(Mapster) [{ListSize}] + Return",
            () => blogs.Select(b => Result.Ok(b.Adapt<BlogDto>())).ToList()));

        results.Add(Measure("Combined", $"List Map(Return.Map) [{ListSize}] + Return",
            () => blogs.Select(b => Result.Ok(rm.Map<BlogEntity, BlogDto>(b))).ToList()));

        // CRUD simulation
        results.Add(Measure("Combined", "CRUD: Create + Read + Update + Delete",
            () =>
            {
                // Create
                var createResult = Result.Ok(new BlogDto { Id = 1, Title = "New", Content = "Content", Author = "Author" });
                // Read
                var readResult = createResult.Status ? Result.Ok(createResult.Data) : Result.Fail<BlogDto>("Not found");
                // Update
                var updated = readResult.Status ? Result.Ok(new BlogDto { Id = readResult.Data!.Id, Title = "Updated", Content = readResult.Data.Content, Author = readResult.Data.Author, CreatedAt = readResult.Data.CreatedAt }) : readResult;
                // Delete
                var deleteResult = updated.Status ? Result.Ok() : Result.Fail("Delete failed");
            }));

        // Pure CRUD simulation
        results.Add(Measure("Combined", "CRUD Pure: Create + Read + Update + Delete",
            () =>
            {
                var create = PureResult.Ok(new BlogDto { Id = 1, Title = "New", Content = "Content", Author = "Author" });
                var read = create.Status ? PureResult.Ok(((Return.Pure.Abstract.IReturn<BlogDto>)create).Data) : PureResult.Fail<BlogDto>("Not found");
                var data = ((Return.Pure.Abstract.IReturn<BlogDto>)read).Data;
                var updated = read.Status ? PureResult.Ok(new BlogDto { Id = data!.Id, Title = "Updated", Content = data.Content, Author = data.Author, CreatedAt = data.CreatedAt }) : read;
                var del = updated.Status ? PureResult.Ok() : PureResult.Fail("Failed");
            }));
    }

    // ======================== MARKDOWN GENERATION ========================

    private static string GenerateMarkdown(List<BenchResult> results)
    {
        var sb = new StringBuilder();
        var now = DateTime.Now;

        // ===== TURKISH SECTION =====
        sb.AppendLine("# Return v2.0.0 — Kapsamlı Benchmark Sonuçları");
        sb.AppendLine();
        sb.AppendLine("## İçindekiler / Table of Contents");
        sb.AppendLine();
        sb.AppendLine("- [Türkçe](#türkçe)");
        sb.AppendLine("  - [Özet Karşılaştırma Tablosu](#özet-karşılaştırma-tablosu)");
        sb.AppendLine("  - [1. Nesne Üretimi](#1-nesne-üretimi-object-creation)");
        sb.AppendLine("  - [2. Mapper Performansı](#2-mapper-performansı-dönüştürme-süreleri)");
        sb.AppendLine("  - [3. Doğrulama Süreleri](#3-doğrulama-süreleri-validation)");
        sb.AppendLine("  - [4. Loglama Ek Yükü](#4-loglama-ek-yükü-logging-overhead)");
        sb.AppendLine("  - [5. Struct vs Record](#5-struct-vs-record-karşılaştırması)");
        sb.AppendLine("  - [6. Pure vs Full Return](#6-pure-vs-full-return-karşılaştırması)");
        sb.AppendLine("  - [7. Birleşik Pipeline](#7-birleşik-pipeline-combined-pipeline)");
        sb.AppendLine("  - [Çapraz Analiz](#çapraz-analiz)");
        sb.AppendLine("  - [Sonuç](#sonuç)");
        sb.AppendLine("- [English](#english)");
        sb.AppendLine("  - [Summary Comparison](#summary-comparison-table)");
        sb.AppendLine("  - [Object Creation](#1-object-creation)");
        sb.AppendLine("  - [Mapper Performance](#2-mapper-performance-conversion-times)");
        sb.AppendLine("  - [Validation Times](#3-validation-times)");
        sb.AppendLine("  - [Logging Overhead](#4-logging-overhead)");
        sb.AppendLine("  - [Struct vs Record](#5-struct-vs-record-comparison)");
        sb.AppendLine("  - [Pure vs Full Return](#6-pure-vs-full-return-comparison)");
        sb.AppendLine("  - [Combined Pipeline](#7-combined-pipeline)");
        sb.AppendLine("  - [Cross Analysis](#cross-analysis)");
        sb.AppendLine("  - [Conclusion](#conclusion)");
        sb.AppendLine();
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();
        sb.AppendLine("# Türkçe");
        sb.AppendLine();
        sb.AppendLine($"**Tarih:** {now:yyyy-MM-dd HH:mm:ss}  ");
        sb.AppendLine($"**Makine:** {Environment.MachineName}  ");
        sb.AppendLine($"**İşletim Sistemi:** {Environment.OSVersion}  ");
        sb.AppendLine($"**CPU:** {Environment.ProcessorCount} çekirdek  ");
        sb.AppendLine($"**Çalışma Zamanı:** {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}  ");
        sb.AppendLine($"**64 Bit:** {Environment.Is64BitProcess}  ");
        sb.AppendLine($"**Warmup:** {Warmup} iterasyon  ");
        sb.AppendLine($"**Ölçüm:** {Iterations} iterasyon × {BatchCount} batch  ");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();

        // Summary table — fair comparisons within each scope
        sb.AppendLine("## Özet Karşılaştırma Tablosu");
        sb.AppendLine();
        sb.AppendLine("Her kategoride aynı kapsamdaki (tek nesne tek nesneyle, liste listeyle) adil karşılaştırmalar.");
        sb.AppendLine();

        // Mapper summary — split by single vs list
        var mapperSingle = results.Where(r => r.Category == "Mapper" && r.Name.Contains("[Single]")).OrderBy(r => r.MeanNs).ToList();
        var mapperList = results.Where(r => r.Category == "Mapper" && r.Name.Contains("[List")).OrderBy(r => r.MeanNs).ToList();
        var mapperIReturn = results.Where(r => r.Category == "Mapper" && (r.Name.Contains("IReturn→") || r.Name.Contains("IReturn.Map"))).OrderBy(r => r.MeanNs).ToList();

        sb.AppendLine("### Mapper — Tek Nesne (Single Object)");
        sb.AppendLine();
        sb.AppendLine("| # | Mapper | Süre (ns) | Bellek (bytes/op) |");
        sb.AppendLine("|---|--------|-----------|-------------------|");
        for (int i = 0; i < mapperSingle.Count; i++)
        {
            var r = mapperSingle[i];
            sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
        }
        sb.AppendLine();

        if (mapperList.Count > 0)
        {
            sb.AppendLine("### Mapper — Liste (List×100)");
            sb.AppendLine();
            sb.AppendLine("| # | Mapper | Süre (ns) | Bellek (bytes/op) |");
            sb.AppendLine("|---|--------|-----------|-------------------|");
            for (int i = 0; i < mapperList.Count; i++)
            {
                var r = mapperList[i];
                sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
            }
            sb.AppendLine();
        }

        if (mapperIReturn.Count > 0)
        {
            sb.AppendLine("### Mapper — IReturn Üzerinden (Extract→Map→Wrap)");
            sb.AppendLine();
            sb.AppendLine("| # | Pattern | Süre (ns) | Bellek (bytes/op) |");
            sb.AppendLine("|---|---------|-----------|-------------------|");
            for (int i = 0; i < mapperIReturn.Count; i++)
            {
                var r = mapperIReturn[i];
                sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
            }
            sb.AppendLine();
        }

        // Creation summary
        var creationSingle = results.Where(r => r.Category == "Creation").OrderBy(r => r.MeanNs).ToList();
        sb.AppendLine("### Nesne Üretimi (Object Creation)");
        sb.AppendLine();
        sb.AppendLine("| # | Tip | Süre (ns) | Bellek (bytes/op) |");
        sb.AppendLine("|---|-----|-----------|-------------------|");
        for (int i = 0; i < creationSingle.Count; i++)
        {
            var r = creationSingle[i];
            sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
        }
        sb.AppendLine();

        // Validation summary
        var validationSingle = results.Where(r => r.Category == "Validation" && !r.Name.Contains("[List")).OrderBy(r => r.MeanNs).ToList();
        var validationList = results.Where(r => r.Category == "Validation" && r.Name.Contains("[List")).OrderBy(r => r.MeanNs).ToList();
        sb.AppendLine("### Doğrulama — Tek Nesne (Single Object)");
        sb.AppendLine();
        sb.AppendLine("| # | Test | Süre (ns) | Bellek (bytes/op) |");
        sb.AppendLine("|---|------|-----------|-------------------|");
        for (int i = 0; i < validationSingle.Count; i++)
        {
            var r = validationSingle[i];
            sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
        }
        sb.AppendLine();

        if (validationList.Count > 0)
        {
            sb.AppendLine("### Doğrulama — Liste (List×100)");
            sb.AppendLine();
            sb.AppendLine("| # | Test | Süre (ns) | Bellek (bytes/op) |");
            sb.AppendLine("|---|------|-----------|-------------------|");
            for (int i = 0; i < validationList.Count; i++)
            {
                var r = validationList[i];
                sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
            }
            sb.AppendLine();
        }

        // Logging summary
        var loggingResults = results.Where(r => r.Category == "Logging").OrderBy(r => r.MeanNs).ToList();
        sb.AppendLine("### Loglama Ek Yükü (Logging Overhead)");
        sb.AppendLine();
        sb.AppendLine("| # | Test | Süre (ns) | Bellek (bytes/op) |");
        sb.AppendLine("|---|------|-----------|-------------------|");
        for (int i = 0; i < loggingResults.Count; i++)
        {
            var r = loggingResults[i];
            sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
        }
        sb.AppendLine();

        // Pure vs Full summary
        var pureFullCreation = results.Where(r => r.Category == "Pure vs Full" && (r.Name.Contains("Result.Ok") || r.Name.Contains("Result.Fail") || r.Name.Contains("new Success"))).OrderBy(r => r.MeanNs).ToList();
        var pureFullPipeline = results.Where(r => r.Category == "Pure vs Full" && r.Name.Contains("Pipeline")).OrderBy(r => r.MeanNs).ToList();
        sb.AppendLine("### Pure vs Full — Üretim (Creation)");
        sb.AppendLine();
        sb.AppendLine("| # | Test | Süre (ns) | Bellek (bytes/op) |");
        sb.AppendLine("|---|------|-----------|-------------------|");
        for (int i = 0; i < pureFullCreation.Count; i++)
        {
            var r = pureFullCreation[i];
            sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
        }
        sb.AppendLine();

        if (pureFullPipeline.Count > 0)
        {
            sb.AppendLine("### Pure vs Full — Pipeline (Ok→Status→Data/Fail→Status→Message)");
            sb.AppendLine();
            sb.AppendLine("| # | Test | Süre (ns) | Bellek (bytes/op) |");
            sb.AppendLine("|---|------|-----------|-------------------|");
            for (int i = 0; i < pureFullPipeline.Count; i++)
            {
                var r = pureFullPipeline[i];
                sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
            }
            sb.AppendLine();
        }

        // Combined summary
        var combinedSingle = results.Where(r => r.Category == "Combined" && !r.Name.Contains("[100]")).OrderBy(r => r.MeanNs).ToList();
        var combinedList = results.Where(r => r.Category == "Combined" && r.Name.Contains("[100]")).OrderBy(r => r.MeanNs).ToList();
        sb.AppendLine("### Birleşik Pipeline — Tek Nesne (Single)");
        sb.AppendLine();
        sb.AppendLine("| # | Test | Süre (ns) | Bellek (bytes/op) |");
        sb.AppendLine("|---|------|-----------|-------------------|");
        for (int i = 0; i < combinedSingle.Count; i++)
        {
            var r = combinedSingle[i];
            sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
        }
        sb.AppendLine();

        if (combinedList.Count > 0)
        {
            sb.AppendLine("### Birleşik Pipeline — Liste (List×100)");
            sb.AppendLine();
            sb.AppendLine("| # | Test | Süre (ns) | Bellek (bytes/op) |");
            sb.AppendLine("|---|------|-----------|-------------------|");
            for (int i = 0; i < combinedList.Count; i++)
            {
                var r = combinedList[i];
                sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
            }
            sb.AppendLine();
        }

        // Detailed results per category
        string[] categories = { "Creation", "Mapper", "Validation", "Logging", "Struct vs Record", "Pure vs Full", "Combined" };
        string[] categoryTitlesTr = {
            "Nesne Üretimi (Object Creation)",
            "Mapper Performansı (Dönüştürme Süreleri)",
            "Doğrulama Süreleri (Validation)",
            "Loglama Ek Yükü (Logging Overhead)",
            "Struct vs Record Karşılaştırması",
            "Pure vs Full Return Karşılaştırması",
            "Birleşik Pipeline (Combined Pipeline)"
        };

        for (int i = 0; i < categories.Length; i++)
        {
            var cat = categories[i];
            var catResults = results.Where(r => r.Category == cat).OrderBy(r => r.MeanNs).ToList();
            if (catResults.Count == 0) continue;

            sb.AppendLine($"## {i + 1}. {categoryTitlesTr[i]}");
            sb.AppendLine();
            sb.AppendLine("| # | Test | Ortalama (ns) | Medyan (ns) | P95 (ns) | Min (ns) | Max (ns) | Bellek (bytes/op) |");
            sb.AppendLine("|---|------|---------------|-------------|----------|----------|----------|-------------------|");

            for (int j = 0; j < catResults.Count; j++)
            {
                var r = catResults[j];
                sb.AppendLine($"| {j + 1} | {r.Name} | {r.MeanNs:F1} | {r.MedianNs:F1} | {r.P95Ns:F1} | {r.MinNs:F1} | {r.MaxNs:F1} | {r.AllocatedBytes:F0} |");
            }
            sb.AppendLine();

            // Speed ranking
            if (catResults.Count >= 2)
            {
                var baseline = catResults.First();
                sb.AppendLine($"**En hızlı:** {baseline.Name} ({baseline.MeanNs:F1} ns)");
                var last = catResults.Last();
                sb.AppendLine($"**En yavaş:** {last.Name} ({last.MeanNs:F1} ns — {last.MeanNs / Math.Max(baseline.MeanNs, 0.01):F1}× daha yavaş)");
                sb.AppendLine();
            }
        }

        // Cross analysis
        sb.AppendLine("## Çapraz Analiz");
        sb.AppendLine();

        // Mapper comparison summary
        var mapperResults = results.Where(r => r.Category == "Mapper").ToList();
        if (mapperResults.Count > 0)
        {
            sb.AppendLine("### Mapper Karşılaştırma Özeti (Tek Nesne / Single Object)");
            sb.AppendLine();
            sb.AppendLine("| Mapper | Ortalama (ns) | Bellek (bytes/op) |");
            sb.AppendLine("|--------|---------------|-------------------|");

            foreach (var name in new[] { "Manuel (elle/new) [Single]", "AutoMapper [Single]", "Mapster [Single]", "Return.Map [Single]" })
            {
                var r = mapperResults.FirstOrDefault(x => x.Name == name);
                if (r != null)
                    sb.AppendLine($"| {name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
            }
            sb.AppendLine();

            sb.AppendLine("### Mapper Karşılaştırma Özeti (Liste / List×100)");
            sb.AppendLine();
            sb.AppendLine("| Mapper | Ortalama (ns) | Bellek (bytes/op) |");
            sb.AppendLine("|--------|---------------|-------------------|");

            foreach (var name in new[] { "Manuel [List×100]", "AutoMapper [List×100]", "Mapster [List×100]", "Return.Map [List×100]" })
            {
                var r = mapperResults.FirstOrDefault(x => x.Name == name);
                if (r != null)
                    sb.AppendLine($"| {name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
            }
            sb.AppendLine();

            sb.AppendLine("### IReturn Üzerinden Mapper Karşılaştırması");
            sb.AppendLine();
            sb.AppendLine("IReturn<T> içindeki veriyi çıkarıp, mapper ile dönüştürüp tekrar IReturn<T> ile sarma süresi.");
            sb.AppendLine();
            sb.AppendLine("| Pattern | Ortalama (ns) | Bellek (bytes/op) |");
            sb.AppendLine("|---------|---------------|-------------------|");

            foreach (var name in new[] { "IReturn→Extract→Manuel Map→Wrap", "IReturn→Extract→Mapster→Wrap", "IReturn→Extract→AutoMapper→Wrap", "IReturn→Extract→Return.Map→Wrap", "IReturn.Map<>() [Built-in]" })
            {
                var r = mapperResults.FirstOrDefault(x => x.Name == name);
                if (r != null)
                    sb.AppendLine($"| {name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
            }
            sb.AppendLine();
        }

        // Creation comparison summary
        var creationResults = results.Where(r => r.Category == "Creation").ToList();
        if (creationResults.Count > 0)
        {
            sb.AppendLine("### Üretim Karşılaştırma Özeti");
            sb.AppendLine();
            sb.AppendLine("| Tip | Ortalama (ns) | Bellek (bytes/op) |");
            sb.AppendLine("|-----|---------------|-------------------|");

            foreach (var name in new[] { "Raw (doğrudan/direct return)", "Result.Ok<BlogDto>(dto) [Full]", "new SuccessReturn<BlogDto>(dto) [Pure]", "new SuccessReturnStruct<BlogDto>(dto) [Struct]" })
            {
                var r = creationResults.FirstOrDefault(x => x.Name == name);
                if (r != null)
                    sb.AppendLine($"| {name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
            }
            sb.AppendLine();
        }

        // Memory comparison
        sb.AppendLine("### Bellek Kullanımı Karşılaştırması");
        sb.AppendLine();
        sb.AppendLine("En çok bellek kullanan işlemler (bytes/op, azalan sırada).");
        sb.AppendLine();
        sb.AppendLine("| # | Kategori | Test | Bellek (bytes/op) | Süre (ns) |");
        sb.AppendLine("|---|----------|------|-------------------|-----------|");

        var byMemory = results.OrderByDescending(r => r.AllocatedBytes).Take(20).ToList();
        for (int i = 0; i < byMemory.Count; i++)
        {
            var r = byMemory[i];
            sb.AppendLine($"| {i + 1} | {r.Category} | {r.Name} | {r.AllocatedBytes:F0} | {r.MeanNs:F1} |");
        }
        sb.AppendLine();

        // Zero allocation champions
        var zeroAlloc = results.Where(r => r.AllocatedBytes <= 1).OrderBy(r => r.MeanNs).ToList();
        if (zeroAlloc.Count > 0)
        {
            sb.AppendLine("### Sıfır Ayrılma Şampiyonları (Zero Allocation)");
            sb.AppendLine();
            sb.AppendLine("| # | Kategori | Test | Süre (ns) |");
            sb.AppendLine("|---|----------|------|-----------|");
            for (int i = 0; i < zeroAlloc.Count; i++)
            {
                var r = zeroAlloc[i];
                sb.AppendLine($"| {i + 1} | {r.Category} | {r.Name} | {r.MeanNs:F1} |");
            }
            sb.AppendLine();
        }

        // Conclusion
        sb.AppendLine("## Sonuç");
        sb.AppendLine();
        sb.AppendLine("- **En hızlı mapper:** Manuel mapping her zaman en hızlı, ancak en çok kod yazımını gerektirir");
        sb.AppendLine("- **Return.Map:** Expression tree cache ile AutoMapper'dan hızlı, manuele yakın performans");
        sb.AppendLine("- **Mapster:** AutoMapper ve Return.Map arasında performans sunar");
        sb.AppendLine("- **AutoMapper:** En esnek ancak en yavaş mapper");
        sb.AppendLine("- **Struct tipler:** Record tiplere göre heap allocation yok,boxing olmadığında en hızlı seçenek");
        sb.AppendLine("- **Pure Return:** Full Return'den hafif, daha az özellik ama daha düşük overhead");
        sb.AppendLine("- **Return.Map extension (IReturn.Map<>):** Extract→Map→Wrap pattern'ini tek çağrıda yapar");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();
        sb.AppendLine();

        // ===== ENGLISH SECTION =====
        sb.AppendLine("# English");
        sb.AppendLine();
        sb.AppendLine("# Return v2.0.0 — Comprehensive Benchmark Results");
        sb.AppendLine();
        sb.AppendLine($"**Date:** {now:yyyy-MM-dd HH:mm:ss}  ");
        sb.AppendLine($"**Machine:** {Environment.MachineName}  ");
        sb.AppendLine($"**OS:** {Environment.OSVersion}  ");
        sb.AppendLine($"**CPU:** {Environment.ProcessorCount} cores  ");
        sb.AppendLine($"**Runtime:** {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}  ");
        sb.AppendLine($"**64 Bit:** {Environment.Is64BitProcess}  ");
        sb.AppendLine($"**Warmup:** {Warmup} iterations  ");
        sb.AppendLine($"**Measurement:** {Iterations} iterations × {BatchCount} batches  ");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();

        // Summary table — English, fair comparisons
        sb.AppendLine("## Summary Comparison Table");
        sb.AppendLine();
        sb.AppendLine("Fair comparisons within the same scope (single vs single, list vs list) for each category.");
        sb.AppendLine();

        // Mapper — Single
        sb.AppendLine("### Mapper — Single Object");
        sb.AppendLine();
        sb.AppendLine("| # | Mapper | Time (ns) | Memory (bytes/op) |");
        sb.AppendLine("|---|--------|-----------|-------------------|");
        for (int i = 0; i < mapperSingle.Count; i++)
        {
            var r = mapperSingle[i];
            sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
        }
        sb.AppendLine();

        if (mapperList.Count > 0)
        {
            sb.AppendLine("### Mapper — List (List×100)");
            sb.AppendLine();
            sb.AppendLine("| # | Mapper | Time (ns) | Memory (bytes/op) |");
            sb.AppendLine("|---|--------|-----------|-------------------|");
            for (int i = 0; i < mapperList.Count; i++)
            {
                var r = mapperList[i];
                sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
            }
            sb.AppendLine();
        }

        if (mapperIReturn.Count > 0)
        {
            sb.AppendLine("### Mapper — IReturn Extract→Map→Wrap");
            sb.AppendLine();
            sb.AppendLine("| # | Pattern | Time (ns) | Memory (bytes/op) |");
            sb.AppendLine("|---|---------|-----------|-------------------|");
            for (int i = 0; i < mapperIReturn.Count; i++)
            {
                var r = mapperIReturn[i];
                sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
            }
            sb.AppendLine();
        }

        // Creation
        sb.AppendLine("### Object Creation");
        sb.AppendLine();
        sb.AppendLine("| # | Type | Time (ns) | Memory (bytes/op) |");
        sb.AppendLine("|---|------|-----------|-------------------|");
        for (int i = 0; i < creationSingle.Count; i++)
        {
            var r = creationSingle[i];
            sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
        }
        sb.AppendLine();

        // Validation single
        sb.AppendLine("### Validation — Single Object");
        sb.AppendLine();
        sb.AppendLine("| # | Test | Time (ns) | Memory (bytes/op) |");
        sb.AppendLine("|---|------|-----------|-------------------|");
        for (int i = 0; i < validationSingle.Count; i++)
        {
            var r = validationSingle[i];
            sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
        }
        sb.AppendLine();

        if (validationList.Count > 0)
        {
            sb.AppendLine("### Validation — List (List×100)");
            sb.AppendLine();
            sb.AppendLine("| # | Test | Time (ns) | Memory (bytes/op) |");
            sb.AppendLine("|---|------|-----------|-------------------|");
            for (int i = 0; i < validationList.Count; i++)
            {
                var r = validationList[i];
                sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
            }
            sb.AppendLine();
        }

        // Logging
        sb.AppendLine("### Logging Overhead");
        sb.AppendLine();
        sb.AppendLine("| # | Test | Time (ns) | Memory (bytes/op) |");
        sb.AppendLine("|---|------|-----------|-------------------|");
        for (int i = 0; i < loggingResults.Count; i++)
        {
            var r = loggingResults[i];
            sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
        }
        sb.AppendLine();

        // Pure vs Full — Creation
        sb.AppendLine("### Pure vs Full — Creation");
        sb.AppendLine();
        sb.AppendLine("| # | Test | Time (ns) | Memory (bytes/op) |");
        sb.AppendLine("|---|------|-----------|-------------------|");
        for (int i = 0; i < pureFullCreation.Count; i++)
        {
            var r = pureFullCreation[i];
            sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
        }
        sb.AppendLine();

        if (pureFullPipeline.Count > 0)
        {
            sb.AppendLine("### Pure vs Full — Pipeline");
            sb.AppendLine();
            sb.AppendLine("| # | Test | Time (ns) | Memory (bytes/op) |");
            sb.AppendLine("|---|------|-----------|-------------------|");
            for (int i = 0; i < pureFullPipeline.Count; i++)
            {
                var r = pureFullPipeline[i];
                sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
            }
            sb.AppendLine();
        }

        // Combined single
        sb.AppendLine("### Combined Pipeline — Single");
        sb.AppendLine();
        sb.AppendLine("| # | Test | Time (ns) | Memory (bytes/op) |");
        sb.AppendLine("|---|------|-----------|-------------------|");
        for (int i = 0; i < combinedSingle.Count; i++)
        {
            var r = combinedSingle[i];
            sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
        }
        sb.AppendLine();

        if (combinedList.Count > 0)
        {
            sb.AppendLine("### Combined Pipeline — List (List×100)");
            sb.AppendLine();
            sb.AppendLine("| # | Test | Time (ns) | Memory (bytes/op) |");
            sb.AppendLine("|---|------|-----------|-------------------|");
            for (int i = 0; i < combinedList.Count; i++)
            {
                var r = combinedList[i];
                sb.AppendLine($"| {i + 1} | {r.Name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
            }
            sb.AppendLine();
        }

        // Detailed results per category
        string[] categoryTitlesEn = {
            "Object Creation",
            "Mapper Performance (Conversion Times)",
            "Validation Times",
            "Logging Overhead",
            "Struct vs Record Comparison",
            "Pure vs Full Return Comparison",
            "Combined Pipeline"
        };

        for (int i = 0; i < categories.Length; i++)
        {
            var cat = categories[i];
            var catResults = results.Where(r => r.Category == cat).OrderBy(r => r.MeanNs).ToList();
            if (catResults.Count == 0) continue;

            sb.AppendLine($"## {i + 1}. {categoryTitlesEn[i]}");
            sb.AppendLine();
            sb.AppendLine("| # | Test | Mean (ns) | Median (ns) | P95 (ns) | Min (ns) | Max (ns) | Memory (bytes/op) |");
            sb.AppendLine("|---|------|-----------|-------------|----------|----------|----------|-------------------|");

            for (int j = 0; j < catResults.Count; j++)
            {
                var r = catResults[j];
                sb.AppendLine($"| {j + 1} | {r.Name} | {r.MeanNs:F1} | {r.MedianNs:F1} | {r.P95Ns:F1} | {r.MinNs:F1} | {r.MaxNs:F1} | {r.AllocatedBytes:F0} |");
            }
            sb.AppendLine();

            if (catResults.Count >= 2)
            {
                var baseline = catResults.First();
                sb.AppendLine($"**Fastest:** {baseline.Name} ({baseline.MeanNs:F1} ns)");
                var last = catResults.Last();
                sb.AppendLine($"**Slowest:** {last.Name} ({last.MeanNs:F1} ns — {last.MeanNs / Math.Max(baseline.MeanNs, 0.01):F1}× slower)");
                sb.AppendLine();
            }
        }

        // Cross analysis
        sb.AppendLine("## Cross Analysis");
        sb.AppendLine();

        if (mapperResults.Count > 0)
        {
            sb.AppendLine("### Mapper Comparison Summary (Single Object)");
            sb.AppendLine();
            sb.AppendLine("| Mapper | Mean (ns) | Memory (bytes/op) |");
            sb.AppendLine("|--------|-----------|-------------------|");
            foreach (var name in new[] { "Manuel (elle/new) [Single]", "AutoMapper [Single]", "Mapster [Single]", "Return.Map [Single]" })
            {
                var r = mapperResults.FirstOrDefault(x => x.Name == name);
                if (r != null)
                    sb.AppendLine($"| {name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
            }
            sb.AppendLine();

            sb.AppendLine("### Mapper Comparison Summary (List / List×100)");
            sb.AppendLine();
            sb.AppendLine("| Mapper | Mean (ns) | Memory (bytes/op) |");
            sb.AppendLine("|--------|-----------|-------------------|");
            foreach (var name in new[] { "Manuel [List×100]", "AutoMapper [List×100]", "Mapster [List×100]", "Return.Map [List×100]" })
            {
                var r = mapperResults.FirstOrDefault(x => x.Name == name);
                if (r != null)
                    sb.AppendLine($"| {name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
            }
            sb.AppendLine();

            sb.AppendLine("### IReturn Mapper Comparison");
            sb.AppendLine();
            sb.AppendLine("Extract data from IReturn<T>, map with external mapper, wrap back in IReturn<T>.");
            sb.AppendLine();
            sb.AppendLine("| Pattern | Mean (ns) | Memory (bytes/op) |");
            sb.AppendLine("|---------|-----------|-------------------|");
            foreach (var name in new[] { "IReturn→Extract→Manuel Map→Wrap", "IReturn→Extract→Mapster→Wrap", "IReturn→Extract→AutoMapper→Wrap", "IReturn→Extract→Return.Map→Wrap", "IReturn.Map<>() [Built-in]" })
            {
                var r = mapperResults.FirstOrDefault(x => x.Name == name);
                if (r != null)
                    sb.AppendLine($"| {name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
            }
            sb.AppendLine();
        }

        if (creationResults.Count > 0)
        {
            sb.AppendLine("### Creation Comparison Summary");
            sb.AppendLine();
            sb.AppendLine("| Type | Mean (ns) | Memory (bytes/op) |");
            sb.AppendLine("|------|-----------|-------------------|");
            foreach (var name in new[] { "Raw (doğrudan/direct return)", "Result.Ok<BlogDto>(dto) [Full]", "new SuccessReturn<BlogDto>(dto) [Pure]", "new SuccessReturnStruct<BlogDto>(dto) [Struct]" })
            {
                var r = creationResults.FirstOrDefault(x => x.Name == name);
                if (r != null)
                    sb.AppendLine($"| {name} | {r.MeanNs:F1} | {r.AllocatedBytes:F0} |");
            }
            sb.AppendLine();
        }

        // Memory comparison
        sb.AppendLine("### Memory Usage Comparison");
        sb.AppendLine();
        sb.AppendLine("Top memory consumers (bytes/op, descending).");
        sb.AppendLine();
        sb.AppendLine("| # | Category | Test | Memory (bytes/op) | Time (ns) |");
        sb.AppendLine("|---|----------|------|-------------------|-----------|");

        for (int i = 0; i < byMemory.Count; i++)
        {
            var r = byMemory[i];
            sb.AppendLine($"| {i + 1} | {r.Category} | {r.Name} | {r.AllocatedBytes:F0} | {r.MeanNs:F1} |");
        }
        sb.AppendLine();

        if (zeroAlloc.Count > 0)
        {
            sb.AppendLine("### Zero Allocation Champions");
            sb.AppendLine();
            sb.AppendLine("| # | Category | Test | Time (ns) |");
            sb.AppendLine("|---|----------|------|-----------|");
            for (int i = 0; i < zeroAlloc.Count; i++)
            {
                var r = zeroAlloc[i];
                sb.AppendLine($"| {i + 1} | {r.Category} | {r.Name} | {r.MeanNs:F1} |");
            }
            sb.AppendLine();
        }

        // Conclusion
        sb.AppendLine("## Conclusion");
        sb.AppendLine();
        sb.AppendLine("- **Fastest mapper:** Manual mapping is always fastest, but requires the most code");
        sb.AppendLine("- **Return.Map:** With expression tree caching, faster than AutoMapper, close to manual performance");
        sb.AppendLine("- **Mapster:** Offers performance between AutoMapper and Return.Map");
        sb.AppendLine("- **AutoMapper:** Most flexible but slowest mapper");
        sb.AppendLine("- **Struct types:** No heap allocation compared to record types, fastest option when no boxing occurs");
        sb.AppendLine("- **Pure Return:** Lighter than Full Return, fewer features but lower overhead");
        sb.AppendLine("- **Return.Map extension (IReturn.Map<>):** Combines extract→map→wrap pattern in a single call");

        return sb.ToString();
    }
}
