using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Return.Abstract;
using Return.Factory;
using Return.Hooks;

namespace Return.Logging.Tests;

public class ReturnLoggingServiceTests : IDisposable
{
	public ReturnLoggingServiceTests() => ReturnHooks.OnCreated = null;
	public void Dispose() => ReturnHooks.OnCreated = null;

	private static (ServiceProvider Services, IHostedService Host, CapturingLogger Target) Create(
		Action<ReturnLoggingOptions>? configure = null, Action<IServiceCollection>? before = null)
	{
		var target = new CapturingLogger();
		var services = new ServiceCollection();
		services.AddSingleton<ILoggerFactory>(target);
		before?.Invoke(services);
		services.AddReturnLogging(o => { o.EnableAsyncLogging = false; o.Template = "{Message}"; configure?.Invoke(o); });
		var provider = services.BuildServiceProvider();
		return (provider, provider.GetRequiredService<IHostedService>(), target);
	}

	// ---- Uçtan uca ----

	[Fact]
	public async Task Results_Are_Logged_Between_Start_And_Stop()
	{
		var (_, host, target) = Create();

		Result.Fail("önce");
		await host.StartAsync(default);
		Result.Fail("arada");
		Result.Warn("eşik altı");
		await host.StopAsync(default);
		Result.Fail("sonra");

		Assert.Contains("arada", target.Single.Text);
		Assert.Equal(LogLevel.Error, target.Single.Level);
		Assert.Equal(new[] { "Return" }, target.Categories);
		Assert.Null(ReturnHooks.OnCreated);
	}

	[Fact]
	public async Task Threshold_And_Filter_Are_Applied()
	{
		var (_, host, target) = Create(o => { o.AutoLogMinSeverity = Severity.Warning; o.Filter = r => r.Message != "atla"; });

		await host.StartAsync(default);
		Result.Ok("başarı");
		Result.Warn("uyarı");
		Result.Fail("atla");
		await host.StopAsync(default);

		Assert.Equal(LogLevel.Warning, target.Single.Level);
	}

	[Fact]
	public async Task Auto_Logging_Can_Be_Disabled()
	{
		var (_, host, target) = Create(o => o.EnableAutoLogging = false);

		await host.StartAsync(default);
		Result.Fail("otomatik");
		Result.Fail("elle").Log();
		await host.StopAsync(default);

		Assert.Contains("elle", target.Single.Text);
	}

	// ---- Kancayı paylaşma ----

	[Fact]
	public async Task Existing_Hook_Is_Kept()
	{
		var count = 0;
		Action<IReturn> metric = _ => count++;
		ReturnHooks.OnCreated = metric;
		var (_, host, target) = Create();

		await host.StartAsync(default);
		Result.Fail("x");
		await host.StopAsync(default);

		Assert.Equal((1, 1), (count, target.Records.Count));
		Assert.Equal(metric, ReturnHooks.OnCreated);
	}

	[Fact]
	public async Task Stopping_One_Host_Does_Not_Stop_The_Other()
	{
		var (_, a, targetA) = Create();
		var (_, b, targetB) = Create();

		await a.StartAsync(default);
		await b.StartAsync(default);
		await a.StopAsync(default);
		Result.Fail("x");
		Result.Ok("y").Log();
		await b.StopAsync(default);

		Assert.Empty(targetA.Records);
		Assert.Equal(2, targetB.Records.Count);
	}

	[Fact]
	public async Task Starting_Twice_Logs_Once()
	{
		var (_, host, target) = Create();

		await host.StartAsync(default);
		await host.StartAsync(default);
		Result.Fail("x");
		await host.StopAsync(default);

		Assert.Single(target.Records);
		Assert.Null(ReturnHooks.OnCreated);
	}

	[Fact]
	public async Task Manual_Log_Does_Not_Use_A_Stopped_Host()
	{
		var (_, host, target) = Create();
		await host.StartAsync(default);
		await host.StopAsync(default);

		Result.Fail("x").Log();

		Assert.Empty(target.Records);
	}

	// ---- Hatalı filtre ve logger ----

	[Fact]
	public async Task Faulty_Filter_Does_Not_Break_The_Result_And_The_Result_Is_Logged()
	{
		var (_, host, target) = Create(o => o.Filter = r => !r.Message!.Contains("t"));
		var original = new Exception("asıl");
		await host.StartAsync(default);

		var result = Result.Fail(original);

		Assert.Same(original, result.Exception);
		Assert.Contains("asıl", target.Single.Text);
	}

	private sealed class FaultyReturnLogger : IReturnLogger
	{
		public void Log(IReturn result) => throw new InvalidOperationException();
		public void Log(IReturn result, string? customMessage, LogLevel? level, LogLanguage? language, string? template) => throw new InvalidOperationException();
	}

	// ---- DI kaydı ----

	[Fact]
	public async Task Custom_ReturnLogger_Is_Used_And_Its_Errors_Do_Not_Reach_The_Caller()
	{
		var custom = new FaultyReturnLogger();
		var (services, host, _) = Create(before: s => s.AddSingleton<IReturnLogger>(custom));

		await host.StartAsync(default);

		Assert.Same(custom, services.GetRequiredService<IReturnLogger>());
		Assert.Equal("x", Result.Fail("x").Message);
	}

	[Fact]
	public async Task Registered_ILogger_Is_Neither_Replaced_Nor_Used()
	{
		var own = new CapturingLogger();
		var (services, host, target) = Create(before: s => s.AddSingleton<ILogger>(own));

		await host.StartAsync(default);
		Result.Fail("x");

		Assert.Same(own, services.GetRequiredService<ILogger>());
		Assert.Empty(own.Records);
		Assert.Single(target.Records);
	}

	[Fact]
	public void Plain_ILogger_Is_Still_Registered_When_Missing()
	{
		Assert.NotNull(Create().Services.GetRequiredService<ILogger>());
	}

	// ---- Elle loglama metotları ----

	[Fact]
	public async Task Manual_Log_Methods_Write_With_Their_Own_Level_And_Language()
	{
		var (_, host, target) = Create(o => o.EnableAutoLogging = false);
		await host.StartAsync(default);

		Result.Ok("m").LogWarning("w");
		Result.Ok("m").LogError("e");
		Result.Ok("m").LogCritical("c");
		Result.Ok("m").LogTurkish();

		Assert.Equal(new[] { (LogLevel.Warning, "w"), (LogLevel.Error, "e"), (LogLevel.Critical, "c") }, target.Records.Take(3).Select(r => (r.Level, r.Text)));
		Assert.Equal(LogLevel.Information, target.Records[3].Level);
		Assert.Contains("başarıyla", target.Records[3].Text);
	}

	[Fact]
	public async Task LogWithTemplate_Uses_The_Argument_As_Template()
	{
		var (_, host, target) = Create(o => o.EnableAutoLogging = false);
		await host.StartAsync(default);
		var result = Result.Fail("x");

		Assert.Same(result, result.LogWithTemplate(LogTemplate.Minimal));
		result.LogWithTemplate(LogTemplate.Minimal, "özel");

		Assert.StartsWith("[Error] ", target.Records[0].Text);
		Assert.DoesNotContain("{", target.Records[0].Text);
		Assert.Equal("[Error] özel", target.Records[1].Text);
	}
}
