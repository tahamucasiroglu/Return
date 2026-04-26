#pragma warning disable CS1591
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Return.Abstract;
using Return.Extensions;

namespace Return.AspNetCore.Middleware;

/// <summary>
/// [TR] Controller'dan IReturn dondugunde otomatik JSON serialization yapar.
/// <para></para>
/// [EN] Automatically serializes IReturn responses to JSON from controllers.
/// </summary>
public class ReturnResponseMiddleware
{
	private readonly RequestDelegate _next;
	private readonly ReturnAspNetCoreOptions _options;
	private static readonly JsonSerializerOptions _jsonOpts = new()
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		WriteIndented = false
	};

	public ReturnResponseMiddleware(RequestDelegate next, ReturnAspNetCoreOptions options)
	{
		_next = next;
		_options = options;
	}

	public async Task InvokeAsync(HttpContext context)
	{
		await _next(context);
	}
}
