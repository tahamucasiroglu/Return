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
	/// configure verilmezse AddReturnAspNetCore ile kaydedilen secenekler kullanilir.
	/// <para></para>
	/// [EN] Adds Return exception handler middleware.
	/// Catches all exceptions and returns IReturn-formatted JSON.
	/// Without configure, the options registered with AddReturnAspNetCore are used.
	/// </summary>
	public static IApplicationBuilder UseReturnExceptionHandler(this IApplicationBuilder app, Action<ReturnAspNetCoreOptions>? configure = null)
	{
		return app.UseMiddleware<ReturnExceptionMiddleware>(CreateOptions(app, configure));
	}

	/// <summary>
	/// [TR] Return response middleware'ini ekler.
	/// configure verilmezse AddReturnAspNetCore ile kaydedilen secenekler kullanilir.
	/// <para></para>
	/// [EN] Adds Return response middleware.
	/// Without configure, the options registered with AddReturnAspNetCore are used.
	/// </summary>
	public static IApplicationBuilder UseReturnResponse(this IApplicationBuilder app, Action<ReturnAspNetCoreOptions>? configure = null)
	{
		return app.UseMiddleware<ReturnResponseMiddleware>(CreateOptions(app, configure));
	}

	private static ReturnAspNetCoreOptions CreateOptions(IApplicationBuilder app, Action<ReturnAspNetCoreOptions>? configure)
	{
		if (configure is null)
			return ReturnResponseWriter.ResolveOptions(app.ApplicationServices);

		var options = new ReturnAspNetCoreOptions();
		configure(options);
		return options;
	}
}
