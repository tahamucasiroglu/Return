using BenchmarkDotNet.Running;
using ReturnBenchmarks;

Console.WriteLine("============================================");
Console.WriteLine("[TR] Return Kütüphanesi Performans Testi");
Console.WriteLine("[EN] Return Library Performance Benchmark");
Console.WriteLine("============================================");
Console.WriteLine();
Console.WriteLine("[TR] Test başlatılıyor... Sonuçlar BenchmarkDotNet.Artifacts klasörüne kaydedilecek.");
Console.WriteLine("[EN] Starting benchmark... Results will be saved to BenchmarkDotNet.Artifacts folder.");
Console.WriteLine();

// var summary = BenchmarkRunner.Run<ReturnBenchmark>();

// Console.WriteLine();
// Console.WriteLine("[TR] Mapper benchmark baslatiliyor...");
// Console.WriteLine("[EN] Starting mapper benchmark...");
// Console.WriteLine();

var mapperSummary = BenchmarkRunner.Run<MapperBenchmark>();

Console.WriteLine();
Console.WriteLine("============================================");
Console.WriteLine("[TR] Test tamamlandı!");
Console.WriteLine("[EN] Benchmark completed!");
Console.WriteLine("============================================");
Console.WriteLine();
// Console.WriteLine($"[TR] Sonuçlar: {summary.ResultsDirectoryPath}");
// Console.WriteLine($"[EN] Results: {summary.ResultsDirectoryPath}");
// Console.WriteLine();
Console.WriteLine($"[TR] Mapper Sonuçları: {mapperSummary.ResultsDirectoryPath}");
Console.WriteLine($"[EN] Mapper Results: {mapperSummary.ResultsDirectoryPath}");
Console.WriteLine();
if (!Console.IsInputRedirected)
{
	Console.WriteLine("[TR] Çıkmak için bir tuşa basın...");
	Console.WriteLine("[EN] Press any key to exit...");
	Console.ReadKey();
}
