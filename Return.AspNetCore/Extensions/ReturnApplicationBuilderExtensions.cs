#pragma warning disable CS1591
using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Return.AspNetCore.Middleware;

namespace Return.AspNetCore.Extensions;

/// <summary>
/// [TR] IApplicationBuilder uzanti metotlari. Program.cs'te kullanilir.
/// <para></para>
/// [EN] IApplicationBuilder extension methods. Used in Program.cs.
/// </summary>
public static class ReturnApplicationBuilderExtensions
{
	/// <summary>
	/// [TR] Return exception handler middleware'ini ekler.
	/// Tum exception'lari yakalar, IReturn formatinda JSON doner.
	/// <para></para>
	/// [EN] Adds Return exception handler middleware.
	/// Catches all exceptions and returns IReturn-formatted JSON.
	/// </summary>
	public static IApplicationBuilder UseReturnExceptionHandler(this IApplicationBuilder app, Action<ReturnAspNetCoreOptions>? configure = null)
	{
		var options = new ReturnAspNetCoreOptions();
		configure?.Invoke(options);

		return app.UseMiddleware<ReturnExceptionMiddleware>(options);
	}

	/// <summary>
	/// [TR] Return response middleware'ini ekler.
	/// <para></para>
	/// [EN] Adds Return response middleware.
	/// </summary>
	public static IApplicationBuilder UseReturnResponse(this IApplicationBuilder app, Action<ReturnAspNetCoreOptions>? configure = null)
	{
		var options = new ReturnAspNetCoreOptions();
		configure?.Invoke(options);

		return app.UseMiddleware<ReturnResponseMiddleware>(options);
	}
}
