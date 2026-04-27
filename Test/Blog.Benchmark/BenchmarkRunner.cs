using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace Blog.Benchmark;

public record VariantResult(
    string Name, string Mapper, string Logger, string ReturnType,
    int Port,
    double GetAllMeanMs, double GetAllP95Ms, double GetAllMinMs, double GetAllMaxMs,
    double GetByIdMeanMs, double GetByIdP95Ms, double GetByIdMinMs, double GetByIdMaxMs,
    double AddMeanMs, double AddP95Ms, double AddMinMs, double AddMaxMs,
    bool Success, string? Error);

public static class Program
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    private static readonly (string Name, int Port)[] Variants =
    {
        ("AutoMapper_Serilog_Return", 5001),
        ("AutoMapper_Serilog_Pure",   5002),
        ("AutoMapper_MEL_Return",     5003),
        ("AutoMapper_MEL_Pure",       5004),
        ("AutoMapper_None_Return",    5005),
        ("AutoMapper_None_Pure",      5006),
        ("Mapster_Serilog_Return",    5007),
        ("Mapster_Serilog_Pure",      5008),
        ("Mapster_MEL_Return",        5009),
        ("Mapster_MEL_Pure",          5010),
        ("Mapster_None_Return",       5011),
        ("Mapster_None_Pure",         5012),
        ("Default_Serilog_Return",    5013),
        ("Default_Serilog_Pure",      5014),
        ("Default_MEL_Return",        5015),
        ("Default_MEL_Pure",          5016),
        ("Default_None_Return",       5017),
        ("Default_None_Pure",         5018),
    };

    private const int WarmupRequests = 5;
    private const int BenchmarkRequests = 50;

    public static void BenchmarkMain(string[] args)
    {
        var testRoot = FindTestRoot();
        var results = new List<VariantResult>();

        Console.WriteLine("=== Return v2.0.0 Blog Benchmark ===");
        Console.WriteLine($"Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine($"Warmup: {WarmupRequests} requests | Iterations: {BenchmarkRequests} requests");
        Console.WriteLine($"Machine: {Environment.MachineName} | OS: {Environment.OSVersion}");
        Console.WriteLine($"CPU Count: {Environment.ProcessorCount}");
        Console.WriteLine(new string('=', 70));

        foreach (var (name, port) in Variants)
        {
            Console.WriteLine($"\n--- {name} (port {port}) ---");

            var parts = name.Split('_');
            var mapper = parts[0];
            var logger = parts[1];
            var returnType = parts[2];

            Process? proc = null;
            try
            {
                proc = StartServer(testRoot, name, port);
                if (proc == null)
                {
                    results.Add(new VariantResult(name, mapper, logger, returnType, port, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, false, "Failed to start server"));
                    continue;
                }

                if (!WaitForServer(port, TimeSpan.FromSeconds(60)))
                {
                    results.Add(new VariantResult(name, mapper, logger, returnType, port, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, false, "Server did not respond in 30s"));
                    continue;
                }

                // Seed data
                SeedData(port);

                // Warmup
                Console.WriteLine("  Warming up...");
                for (int i = 0; i < WarmupRequests; i++)
                {
                    SendGetAll(port);
                    SendGetById(port, 1);
                    SendAdd(port);
                }

                // Benchmark GetAll
                var getAllMs = BenchmarkAction(() => SendGetAll(port), BenchmarkRequests);
                Console.WriteLine($"  GetAll:  mean={getAllMs.Mean:F2}ms  p95={getAllMs.P95:F2}ms  min={getAllMs.Min:F2}ms  max={getAllMs.Max:F2}ms");

                // Benchmark GetById
                var getByIdMs = BenchmarkAction(() => SendGetById(port, 1), BenchmarkRequests);
                Console.WriteLine($"  GetById: mean={getByIdMs.Mean:F2}ms  p95={getByIdMs.P95:F2}ms  min={getByIdMs.Min:F2}ms  max={getByIdMs.Max:F2}ms");

                // Benchmark Add
                var addMs = BenchmarkAction(() => SendAdd(port), BenchmarkRequests);
                Console.WriteLine($"  Add:     mean={addMs.Mean:F2}ms  p95={addMs.P95:F2}ms  min={addMs.Min:F2}ms  max={addMs.Max:F2}ms");

                results.Add(new VariantResult(name, mapper, logger, returnType, port,
                    getAllMs.Mean, getAllMs.P95, getAllMs.Min, getAllMs.Max,
                    getByIdMs.Mean, getByIdMs.P95, getByIdMs.Min, getByIdMs.Max,
                    addMs.Mean, addMs.P95, addMs.Min, addMs.Max,
                    true, null));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ERROR: {ex.Message}");
                results.Add(new VariantResult(name, mapper, logger, returnType, port, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, false, ex.Message));
            }
            finally
            {
                if (proc != null && !proc.HasExited)
                {
                    try
                    {
                        proc.Kill(true);
                        proc.WaitForExit(5000);
                    }
                    catch { }
                }
            }
        }

        var md = GenerateMarkdown(results);
        var outputPath = Path.Combine(testRoot, "Blog.Benchmark", "RESULTS.md");
        File.WriteAllText(outputPath, md);
        Console.WriteLine($"\n\nResults saved to: {outputPath}");
        Console.WriteLine(md);
    }

    private static string FindTestRoot()
    {
        var dir = AppContext.BaseDirectory;
        while (dir != null)
        {
            if (Directory.Exists(Path.Combine(dir, "Test")))
                return Path.Combine(dir, "Test");
            if (Directory.Exists(Path.Combine(dir, "Blog.Shared")))
                return dir;
            dir = Directory.GetParent(dir)?.FullName;
        }
        throw new DirectoryNotFoundException("Cannot find Test root directory");
    }

    private static Process? StartServer(string testRoot, string name, int port)
    {
        var apiDir = Path.Combine(testRoot, name, "Api");
        if (!Directory.Exists(apiDir)) return null;

        var psi = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = $"run --project \"{apiDir}\"",
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        try
        {
            var proc = Process.Start(psi);
            if (proc != null)
            {
                proc.BeginOutputReadLine();
                proc.BeginErrorReadLine();
            }
            return proc;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Failed to start: {ex.Message}");
            return null;
        }
    }

    private static bool WaitForServer(int port, TimeSpan timeout)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
        var sw = Stopwatch.StartNew();
        while (sw.Elapsed < timeout)
        {
            try
            {
                var response = client.GetAsync($"http://localhost:{port}/api/blog").Result;
                if (response.IsSuccessStatusCode) return true;
            }
            catch { }
            Thread.Sleep(500);
        }
        return false;
    }

    private static void SeedData(int port)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        for (int i = 0; i < 5; i++)
        {
            var payload = new { Title = $"Seed Blog {i + 1}", Content = $"Content {i + 1}", Author = "Seeder" };
            var json = JsonSerializer.Serialize(payload, JsonOpts);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            try { client.PostAsync($"http://localhost:{port}/api/blog", content).Wait(); }
            catch { }
        }
    }

    private static string SendGetAll(int port)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        return client.GetStringAsync($"http://localhost:{port}/api/blog").Result;
    }

    private static string SendGetById(int port, int id)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        return client.GetStringAsync($"http://localhost:{port}/api/blog/{id}").Result;
    }

    private static string SendAdd(int port)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        var payload = new { Title = $"Bench {Guid.NewGuid():N}", Content = "Bench", Author = "Bot" };
        var json = JsonSerializer.Serialize(payload, JsonOpts);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var resp = client.PostAsync($"http://localhost:{port}/api/blog", content).Result;
        return resp.Content.ReadAsStringAsync().Result;
    }

    private static (double Mean, double P95, double Min, double Max) BenchmarkAction(Action action, int iterations)
    {
        var times = new List<double>(iterations);
        var sw = new Stopwatch();

        for (int i = 0; i < iterations; i++)
        {
            sw.Restart();
            action();
            sw.Stop();
            times.Add(sw.Elapsed.TotalMilliseconds);
        }

        times.Sort();
        var mean = times.Average();
        var p95Index = (int)Math.Ceiling(0.95 * times.Count) - 1;
        var p95 = times[p95Index];
        return (mean, p95, times[0], times[^1]);
    }

    private static string GenerateMarkdown(List<VariantResult> results)
    {
        var sb = new StringBuilder();
        var now = DateTime.Now;

        sb.AppendLine("# Return v2.0.0 Blog Benchmark Results");
        sb.AppendLine();
        sb.AppendLine($"**Date:** {now:yyyy-MM-dd HH:mm:ss}  ");
        sb.AppendLine($"**Machine:** {Environment.MachineName}  ");
        sb.AppendLine($"**OS:** {Environment.OSVersion}  ");
        sb.AppendLine($"**CPU Count:** {Environment.ProcessorCount}  ");
        sb.AppendLine($"**Warmup:** {WarmupRequests} requests per endpoint  ");
        sb.AppendLine($"**Iterations:** {BenchmarkRequests} requests per endpoint  ");
        sb.AppendLine($"**Database:** SQL Server LocalDB  ");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();

        sb.AppendLine("## Test Combinations");
        sb.AppendLine();
        sb.AppendLine("| # | Mapper | Logger | Return Type | Port | Status |");
        sb.AppendLine("|---|--------|--------|-------------|------|--------|");
        for (int i = 0; i < results.Count; i++)
        {
            var r = results[i];
            var status = r.Success ? "OK" : $"FAIL: {r.Error}";
            sb.AppendLine($"| {i + 1} | {r.Mapper} | {r.Logger} | {r.ReturnType} | {r.Port} | {status} |");
        }
        sb.AppendLine();

        // GetAll Results
        sb.AppendLine("## GET /api/blog (GetAll)");
        sb.AppendLine();
        sb.AppendLine("Tum bloglari listeler. Mapper performansini dogrudan olcer.");
        sb.AppendLine();
        sb.AppendLine("| Variant | Mean (ms) | P95 (ms) | Min (ms) | Max (ms) |");
        sb.AppendLine("|---------|-----------|----------|----------|----------|");
        foreach (var r in results.Where(r => r.Success).OrderBy(r => r.GetAllMeanMs))
        {
            sb.AppendLine($"| {r.Name} | {r.GetAllMeanMs:F2} | {r.GetAllP95Ms:F2} | {r.GetAllMinMs:F2} | {r.GetAllMaxMs:F2} |");
        }
        sb.AppendLine();

        // GetById Results
        sb.AppendLine("## GET /api/blog/1 (GetById)");
        sb.AppendLine();
        sb.AppendLine("Tek bir blog detayini getirir. Mapper + veritabani sorgu performansini olcer.");
        sb.AppendLine();
        sb.AppendLine("| Variant | Mean (ms) | P95 (ms) | Min (ms) | Max (ms) |");
        sb.AppendLine("|---------|-----------|----------|----------|----------|");
        foreach (var r in results.Where(r => r.Success).OrderBy(r => r.GetByIdMeanMs))
        {
            sb.AppendLine($"| {r.Name} | {r.GetByIdMeanMs:F2} | {r.GetByIdP95Ms:F2} | {r.GetByIdMinMs:F2} | {r.GetByIdMaxMs:F2} |");
        }
        sb.AppendLine();

        // Add Results
        sb.AppendLine("## POST /api/blog (Add)");
        sb.AppendLine();
        sb.AppendLine("Yeni blog olusturur. Mapper + INSERT + logger overhead'ini olcer.");
        sb.AppendLine();
        sb.AppendLine("| Variant | Mean (ms) | P95 (ms) | Min (ms) | Max (ms) |");
        sb.AppendLine("|---------|-----------|----------|----------|----------|");
        foreach (var r in results.Where(r => r.Success).OrderBy(r => r.AddMeanMs))
        {
            sb.AppendLine($"| {r.Name} | {r.AddMeanMs:F2} | {r.AddP95Ms:F2} | {r.AddMinMs:F2} | {r.AddMaxMs:F2} |");
        }
        sb.AppendLine();

        // Comparison Tables
        var successful = results.Where(r => r.Success).ToList();

        // By Mapper
        sb.AppendLine("## Comparison: By Mapper");
        sb.AppendLine();
        sb.AppendLine("Mapper bazli ortalama performans karsilastirmasi.");
        sb.AppendLine();
        sb.AppendLine("| Mapper | GetAll Avg (ms) | GetById Avg (ms) | Add Avg (ms) |");
        sb.AppendLine("|--------|-----------------|------------------|--------------|");
        foreach (var mapper in new[] { "AutoMapper", "Mapster", "Default" })
        {
            var group = successful.Where(r => r.Mapper == mapper).ToList();
            if (group.Count == 0) continue;
            sb.AppendLine($"| {mapper} | {group.Average(r => r.GetAllMeanMs):F2} | {group.Average(r => r.GetByIdMeanMs):F2} | {group.Average(r => r.AddMeanMs):F2} |");
        }
        sb.AppendLine();

        // By Logger
        sb.AppendLine("## Comparison: By Logger");
        sb.AppendLine();
        sb.AppendLine("Logger bazli ortalama performans karsilastirmasi.");
        sb.AppendLine();
        sb.AppendLine("| Logger | GetAll Avg (ms) | GetById Avg (ms) | Add Avg (ms) |");
        sb.AppendLine("|--------|-----------------|------------------|--------------|");
        foreach (var logger in new[] { "Serilog", "MEL", "None" })
        {
            var group = successful.Where(r => r.Logger == logger).ToList();
            if (group.Count == 0) continue;
            sb.AppendLine($"| {logger} | {group.Average(r => r.GetAllMeanMs):F2} | {group.Average(r => r.GetByIdMeanMs):F2} | {group.Average(r => r.AddMeanMs):F2} |");
        }
        sb.AppendLine();

        // By Return Type
        sb.AppendLine("## Comparison: Return vs Pure");
        sb.AppendLine();
        sb.AppendLine("Full Return (auto-log) ve Pure (manuel) performans karsilastirmasi.");
        sb.AppendLine();
        sb.AppendLine("| Return Type | GetAll Avg (ms) | GetById Avg (ms) | Add Avg (ms) |");
        sb.AppendLine("|-------------|-----------------|------------------|--------------|");
        foreach (var rt in new[] { "Return", "Pure" })
        {
            var group = successful.Where(r => r.ReturnType == rt).ToList();
            if (group.Count == 0) continue;
            sb.AppendLine($"| {rt} | {group.Average(r => r.GetAllMeanMs):F2} | {group.Average(r => r.GetByIdMeanMs):F2} | {group.Average(r => r.AddMeanMs):F2} |");
        }
        sb.AppendLine();

        // Overall Ranking
        sb.AppendLine("## Overall Ranking (by total mean)");
        sb.AppendLine();
        sb.AppendLine("Tum endpointlerin ortalama performans siralamasi (en hizli >> en yavas).");
        sb.AppendLine();
        sb.AppendLine("| Rank | Variant | Total Avg (ms) | GetAll | GetById | Add |");
        sb.AppendLine("|------|---------|----------------|--------|---------|-----|");
        var ranked = successful
            .Select(r => new { r.Name, Total = r.GetAllMeanMs + r.GetByIdMeanMs + r.AddMeanMs, r.GetAllMeanMs, r.GetByIdMeanMs, r.AddMeanMs })
            .OrderBy(x => x.Total)
            .ToList();
        for (int i = 0; i < ranked.Count; i++)
        {
            var r = ranked[i];
            sb.AppendLine($"| {i + 1} | {r.Name} | {r.Total:F2} | {r.GetAllMeanMs:F2} | {r.GetByIdMeanMs:F2} | {r.AddMeanMs:F2} |");
        }
        sb.AppendLine();

        // Architecture Notes
        sb.AppendLine("## Architecture Notes");
        sb.AppendLine();
        sb.AppendLine("### Return (Full)");
        sb.AppendLine("- `IReturn<T>` / `IReturn` interface'leri kullanir");
        sb.AppendLine("- `Result.Ok()` / `Result.Fail()` factory metodlari");
        sb.AppendLine("- `Return.Logging` ile otomatik loglama (Serilog veya MEL)");
        sb.AppendLine("- `Return.Map` ile dahili mapping destegi");
        sb.AppendLine("- Severity, ErrorCode, Context, TraceId gibi ek ozellikler");
        sb.AppendLine();
        sb.AppendLine("### Pure");
        sb.AppendLine("- `SuccessReturn<T>` / `ErrorReturn<T>` concrete tipler");
        sb.AppendLine("- Manuel `try/catch` ve loglama");
        sb.AppendLine("- Daha hafif, daha az ozellik");
        sb.AppendLine("- `Return.Pure.Abstract.IReturn<T>` interface");
        sb.AppendLine();
        sb.AppendLine("### Mappers");
        sb.AppendLine("- **AutoMapper**: Reflection-based mapping, en yavas ancak en esnek");
        sb.AppendLine("- **Mapster**: Compile-time code generation, daha hizli");
        sb.AppendLine("- **Default**: Manuel `.Select()` ile mapping, en hizli");
        sb.AppendLine();

        return sb.ToString();
    }
}
