#pragma warning disable CS1591
using System;
using Microsoft.Extensions.DependencyInjection;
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
	/// <para></para>
	/// [EN] Registers Return logging in the DI container.
	/// Use in Program.cs: services.AddReturnLogging(options => { ... });
	/// </summary>
	public static IServiceCollection AddReturnLogging(this IServiceCollection services, Action<ReturnLoggingOptions>? configure = null)
	{
		var options = new ReturnLoggingOptions();
		configure?.Invoke(options);

		services.AddSingleton(options);
			services.AddSingleton<ILogger>(sp => sp.GetRequiredService<ILoggerFactory>().CreateLogger("Return"));
		services.AddSingleton<IReturnLogger, ReturnLogger>();
		services.AddHostedService<ReturnLoggingService>();

		return services;
	}
}
