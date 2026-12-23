#pragma warning disable CS1591
using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace Return.Logging;

/// <summary>
/// [TR] DI kaydı ve manuel loglama extension method'ları.
/// <para></para>
/// [EN] DI registration and manual logging extension methods.
/// </summary>
public static class ReturnLoggingExtensions
{
	/// <summary>
	/// [TR] Return loglamayı DI container'a kaydeder.
	/// Program.cs içinde kullanılır: services.AddReturnLogging(options => { ... });
	/// Daha önce kaydedilmiş IReturnLogger ve ILogger korunur.
	/// <para></para>
	/// [EN] Registers Return logging in the DI container.
	/// Use in Program.cs: services.AddReturnLogging(options => { ... });
	/// An IReturnLogger or ILogger registered earlier is kept.
	/// </summary>
	public static IServiceCollection AddReturnLogging(this IServiceCollection services, Action<ReturnLoggingOptions>? configure = null)
	{
		var options = new ReturnLoggingOptions();
		configure?.Invoke(options);

		services.AddSingleton(options);
		services.TryAddSingleton(CreateLogger);
		services.TryAddSingleton<IReturnLogger>(sp => new ReturnLogger(CreateLogger(sp), sp.GetRequiredService<ReturnLoggingOptions>()));
		services.AddHostedService<ReturnLoggingService>();

		return services;
	}

	private static ILogger CreateLogger(IServiceProvider services) =>
		services.GetRequiredService<ILoggerFactory>().CreateLogger("Return");
}
