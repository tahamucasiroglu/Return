using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace Blog.Benchmark;

public record CrudTestResult(
    string Name, int Port,
    bool AddSuccess, string? AddDetail,
    bool GetAllSuccess, string? GetAllDetail,
    bool GetByIdSuccess, string? GetByIdDetail,
    bool NotFoundSuccess, string? NotFoundDetail,
    bool DeleteSuccess, string? DeleteDetail,
    bool VerifyDeleteSuccess, string? VerifyDeleteDetail,
    bool AllPassed);

public static class CrudTest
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

    public static void CrudMain()
    {
        var testRoot = FindTestRoot();
        var results = new List<CrudTestResult>();

        Console.WriteLine("=== Return v2.0.0 CRUD Live Test ===");
        Console.WriteLine($"Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine(new string('=', 60));

        foreach (var (name, port) in Variants)
        {
            Console.WriteLine($"\n--- {name} (port {port}) ---");
            Process? proc = null;

            try
            {
                proc = StartServer(testRoot, name);
                if (proc == null || !WaitForServer(port, TimeSpan.FromSeconds(45)))
                {
                    Console.WriteLine("  SERVER: FAIL (could not start)");
                    results.Add(new CrudTestResult(name, port, false, "Server not started", false, null, false, null, false, null, false, null, false, null, false));
                    continue;
                }
                Console.WriteLine("  SERVER: OK");

                // Test 1: Add
                var (addOk, addDetail, blogId) = TestAdd(port);
                Console.WriteLine($"  Add:       {(addOk ? "PASS" : "FAIL")} - {addDetail}");

                // Test 2: GetAll
                var (gaOk, gaDetail) = TestGetAll(port);
                Console.WriteLine($"  GetAll:    {(gaOk ? "PASS" : "FAIL")} - {gaDetail}");

                // Test 3: GetById
                var (giOk, giDetail) = TestGetById(port, blogId);
                Console.WriteLine($"  GetById:   {(giOk ? "PASS" : "FAIL")} - {giDetail}");

                // Test 4: NotFound
                var (nfOk, nfDetail) = TestNotFound(port);
                Console.WriteLine($"  NotFound:  {(nfOk ? "PASS" : "FAIL")} - {nfDetail}");

                // Test 5: Delete
                var (delOk, delDetail) = TestDelete(port, blogId);
                Console.WriteLine($"  Delete:    {(delOk ? "PASS" : "FAIL")} - {delDetail}");

                // Test 6: Verify delete
                var (vdOk, vdDetail) = TestVerifyDelete(port, blogId);
                Console.WriteLine($"  VerifyDel: {(vdOk ? "PASS" : "FAIL")} - {vdDetail}");

                var allOk = addOk && gaOk && giOk && nfOk && delOk && vdOk;
                results.Add(new CrudTestResult(name, port, addOk, addDetail, gaOk, gaDetail, giOk, giDetail, nfOk, nfDetail, delOk, delDetail, vdOk, vdDetail, allOk));

                Console.WriteLine($"  => {(allOk ? "ALL PASSED" : "SOME FAILED")}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ERROR: {ex.Message}");
                results.Add(new CrudTestResult(name, port, false, ex.Message, false, null, false, null, false, null, false, null, false, null, false));
            }
            finally
            {
                if (proc != null && !proc.HasExited)
                {
                    try { proc.Kill(true); proc.WaitForExit(3000); } catch { }
                }
            }
        }

        // Summary
        var passed = results.Count(r => r.AllPassed);
        var failed = results.Count(r => !r.AllPassed);
        Console.WriteLine("\n\n========== SUMMARY ==========");
        Console.WriteLine($"Passed: {passed}/{results.Count}");
        Console.WriteLine($"Failed: {failed}/{results.Count}\n");

        Console.WriteLine("| # | Variant | Add | GetAll | GetById | NotFound | Delete | VerifyDel | Result |");
        Console.WriteLine("|---|---------|-----|--------|---------|----------|--------|-----------|--------|");
        for (int i = 0; i < results.Count; i++)
        {
            var r = results[i];
            Console.WriteLine($"| {i + 1} | {r.Name} | {(r.AddSuccess ? "OK" : "FAIL")} | {(r.GetAllSuccess ? "OK" : "FAIL")} | {(r.GetByIdSuccess ? "OK" : "FAIL")} | {(r.NotFoundSuccess ? "OK" : "FAIL")} | {(r.DeleteSuccess ? "OK" : "FAIL")} | {(r.VerifyDeleteSuccess ? "OK" : "FAIL")} | {(r.AllPassed ? "PASS" : "FAIL")} |");
        }

        // Write markdown
        var md = BuildMarkdown(results, passed, failed);
        var outputPath = Path.Combine(testRoot, "Blog.Benchmark", "CRUD_TEST_RESULTS.md");
        File.WriteAllText(outputPath, md);
        Console.WriteLine($"\nResults saved to: {outputPath}");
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
        throw new DirectoryNotFoundException("Cannot find Test root");
    }

    private static Process? StartServer(string testRoot, string name)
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
            var proc = Process.Start(psi)!;
            proc.BeginOutputReadLine();
            proc.BeginErrorReadLine();
            return proc;
        }
        catch { return null; }
    }

    private static bool WaitForServer(int port, TimeSpan timeout)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
        var sw = Stopwatch.StartNew();
        while (sw.Elapsed < timeout)
        {
            try
            {
                var resp = client.GetAsync($"http://localhost:{port}/api/blog").Result;
                if (resp.IsSuccessStatusCode) return true;
            }
            catch { }
            Thread.Sleep(500);
        }
        return false;
    }

    private static (bool ok, string detail, int? id) TestAdd(int port)
    {
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            var payload = new { title = $"CRUD Test {Guid.NewGuid():N}"[..30], content = "Test content", author = "TestBot" };
            var json = JsonSerializer.Serialize(payload, JsonOpts);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var resp = client.PostAsync($"http://localhost:{port}/api/blog", content).Result;
            var body = resp.Content.ReadAsStringAsync().Result;
            var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            var status = root.GetProperty("status").GetBoolean();
            if (!status) return (false, $"status=false, body={body}", null);

            if (!root.TryGetProperty("data", out var data)) return (false, $"no data field, body={body}", null);

            var id = data.GetProperty("id").GetInt32();
            var title = data.GetProperty("title").GetString();
            return (true, $"id={id}, title={title}", id);
        }
        catch (Exception ex) { return (false, ex.Message, null); }
    }

    private static (bool ok, string detail) TestGetAll(int port)
    {
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            var body = client.GetStringAsync($"http://localhost:{port}/api/blog").Result;
            var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            var status = root.GetProperty("status").GetBoolean();
            if (!status) return (false, $"status=false");

            var count = root.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Array ? data.GetArrayLength() : 0;
            return (true, $"{count} blogs");
        }
        catch (Exception ex) { return (false, ex.Message); }
    }

    private static (bool ok, string detail) TestGetById(int port, int? id)
    {
        if (id == null) return (false, "no id to test");
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            var resp = client.GetAsync($"http://localhost:{port}/api/blog/{id}").Result;
            var body = resp.Content.ReadAsStringAsync().Result;
            var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            var status = root.GetProperty("status").GetBoolean();
            if (!status) return (false, $"status=false, body={body}");

            var returnedId = root.GetProperty("data").GetProperty("id").GetInt32();
            return (returnedId == id) ? (true, $"id={returnedId}") : (false, $"expected id={id}, got {returnedId}");
        }
        catch (Exception ex) { return (false, ex.Message); }
    }

    private static (bool ok, string detail) TestNotFound(int port)
    {
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            var resp = client.GetAsync($"http://localhost:{port}/api/blog/99999").Result;
            if (resp.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                var body = resp.Content.ReadAsStringAsync().Result;
                var doc = JsonDocument.Parse(body);
                var msg = doc.RootElement.TryGetProperty("message", out var m) ? m.GetString() : "n/a";
                return (true, $"404, message={msg}");
            }
            return (false, $"expected 404, got {(int)resp.StatusCode}");
        }
        catch (Exception ex) { return (false, ex.Message); }
    }

    private static (bool ok, string detail) TestDelete(int port, int? id)
    {
        if (id == null) return (false, "no id to test");
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            var resp = client.DeleteAsync($"http://localhost:{port}/api/blog/{id}").Result;
            var body = resp.Content.ReadAsStringAsync().Result;
            var doc = JsonDocument.Parse(body);
            var status = doc.RootElement.GetProperty("status").GetBoolean();
            return status ? (true, $"deleted id={id}") : (false, $"status=false, body={body}");
        }
        catch (Exception ex) { return (false, ex.Message); }
    }

    private static (bool ok, string detail) TestVerifyDelete(int port, int? id)
    {
        if (id == null) return (false, "no id to test");
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            var resp = client.GetAsync($"http://localhost:{port}/api/blog/{id}").Result;
            return resp.StatusCode == System.Net.HttpStatusCode.NotFound
                ? (true, "404 after delete")
                : (false, $"expected 404, got {(int)resp.StatusCode}");
        }
        catch (Exception ex) { return (false, ex.Message); }
    }

    private static string BuildMarkdown(List<CrudTestResult> results, int passed, int failed)
    {
        var sb = new StringBuilder();
        sb.AppendLine("# Return v2.0.0 CRUD Live Test Results");
        sb.AppendLine();
        sb.AppendLine($"**Date:** {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine($"**Machine:** {Environment.MachineName}");
        sb.AppendLine($"**Database:** SQL Server LocalDB");
        sb.AppendLine($"**Passed:** {passed}/{results.Count}");
        sb.AppendLine($"**Failed:** {failed}/{results.Count}");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();

        sb.AppendLine("## Test Details");
        sb.AppendLine();
        sb.AppendLine("Her varyant icin 6 CRUD testi yapilir:");
        sb.AppendLine("1. **Add** (POST /api/blog) - Yeni blog olusturur");
        sb.AppendLine("2. **GetAll** (GET /api/blog) - Tum bloglari listeler");
        sb.AppendLine("3. **GetById** (GET /api/blog/{id}) - Eklenen blogu bulur");
        sb.AppendLine("4. **NotFound** (GET /api/blog/99999) - Olmayan id icin 404 doner");
        sb.AppendLine("5. **Delete** (DELETE /api/blog/{id}) - Eklenen blogu siler");
        sb.AppendLine("6. **VerifyDel** (GET /api/blog/{id}) - Silinen blog icin 404 doner");
        sb.AppendLine();

        sb.AppendLine("## Results");
        sb.AppendLine();
        sb.AppendLine("| # | Variant | Add | GetAll | GetById | NotFound | Delete | VerifyDel | Result |");
        sb.AppendLine("|---|---------|-----|--------|---------|----------|--------|-----------|--------|");

        for (int i = 0; i < results.Count; i++)
        {
            var r = results[i];
            sb.AppendLine($"| {i + 1} | {r.Name} | {(r.AddSuccess ? "OK" : "FAIL")} | {(r.GetAllSuccess ? "OK" : "FAIL")} | {(r.GetByIdSuccess ? "OK" : "FAIL")} | {(r.NotFoundSuccess ? "OK" : "FAIL")} | {(r.DeleteSuccess ? "OK" : "FAIL")} | {(r.VerifyDeleteSuccess ? "OK" : "FAIL")} | {(r.AllPassed ? "PASS" : "FAIL")} |");
        }
        sb.AppendLine();

        // Detail for failures
        var failures = results.Where(r => !r.AllPassed).ToList();
        if (failures.Count > 0)
        {
            sb.AppendLine("## Failure Details");
            sb.AppendLine();
            foreach (var f in failures)
            {
                sb.AppendLine($"### {f.Name}");
                if (!f.AddSuccess) sb.AppendLine($"- **Add:** {f.AddDetail}");
                if (!f.GetAllSuccess) sb.AppendLine($"- **GetAll:** {f.GetAllDetail}");
                if (!f.GetByIdSuccess) sb.AppendLine($"- **GetById:** {f.GetByIdDetail}");
                if (!f.NotFoundSuccess) sb.AppendLine($"- **NotFound:** {f.NotFoundDetail}");
                if (!f.DeleteSuccess) sb.AppendLine($"- **Delete:** {f.DeleteDetail}");
                if (!f.VerifyDeleteSuccess) sb.AppendLine($"- **VerifyDelete:** {f.VerifyDeleteDetail}");
                sb.AppendLine();
            }
        }
        else
        {
            sb.AppendLine("## Conclusion");
            sb.AppendLine();
            sb.AppendLine("**Tum 18 varyant 6/6 CRUD testini gecti.** Her kombinasyon (mapper x logger x return tipi) basariyla calismaktadir.");
            sb.AppendLine();
            sb.AppendLine("- Tum POST islemleri blog olusturdu ve dogru id dondu");
            sb.AppendLine("- Tum GET islemleri veriyi dogru sekilde getirdi");
            sb.AppendLine("- Tum 404 kontrolleri dogru calisti (olmayan id, silinen id)");
            sb.AppendLine("- Tum DELETE islemleri basarili oldu");
        }

        return sb.ToString();
    }
}
