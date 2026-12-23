using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Logging;

namespace Return.AspNetCore.Tests;

public sealed record User(string Name);

internal static class TestHttp
{
	public static DefaultHttpContext NewContext()
	{
		var context = new DefaultHttpContext { TraceIdentifier = "http-1" };
		context.Response.Body = new MemoryStream();
		return context;
	}

	public static string BodyText(this HttpContext context) =>
		System.Text.Encoding.UTF8.GetString(((MemoryStream)context.Response.Body).ToArray());

	public static JsonElement BodyJson(this HttpContext context) => JsonDocument.Parse(context.BodyText()).RootElement;

	/// <summary>Kestrel'i boş bir yerel kapıda açar; TestServer'ın yakalamadığı sunucu kurallarını da sınar.</summary>
	public static async Task<(WebApplication App, HttpClient Client, LogSink Logs)> StartAsync(
		Action<WebApplicationBuilder>? services, Action<WebApplication> configure)
	{
		var logs = new LogSink();
		var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Production" });
		builder.Logging.ClearProviders().AddProvider(logs);
		builder.WebHost.UseUrls("http://127.0.0.1:0");
		services?.Invoke(builder);

		var app = builder.Build();
		configure(app);
		await app.StartAsync();
		return (app, new HttpClient { BaseAddress = new Uri(app.Urls.First()) }, logs);
	}
}

internal sealed class StartedResponseFeature : HttpResponseFeature
{
	public override bool HasStarted => true;
}

internal sealed class SingleServiceProvider(Type type, object instance) : IServiceProvider
{
	public object? GetService(Type serviceType) => serviceType == type ? instance : null;
}

internal sealed class LogSink : ILoggerProvider, ILoggerFactory
{
	public List<(string Category, LogLevel Level, string Text, Exception? Exception)> Entries { get; } = new();

	public ILogger CreateLogger(string categoryName) => new Logger(this, categoryName);
	public void AddProvider(ILoggerProvider provider) { }
	public void Dispose() { }

	private sealed class Logger(LogSink sink, string category) : ILogger
	{
		public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
		public bool IsEnabled(LogLevel logLevel) => true;

		public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
		{
			lock (sink.Entries)
				sink.Entries.Add((category, logLevel, formatter(state, exception), exception));
		}
	}
}
