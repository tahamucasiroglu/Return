#pragma warning disable CS1591
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Return.Abstract;
using Return.Extensions;

namespace Return.AspNetCore.Middleware;

/// <summary>
/// [TR] Controller'dan IReturn dondugunde otomatik JSON response uretir.
/// Dogru HTTP status kodunu severity'ye gore belirler.
/// <para></para>
/// [EN] Automatically produces JSON response when controller returns IReturn.
/// Sets correct HTTP status code based on severity.
/// </summary>
public class ReturnResponseMiddleware
{
	private readonly RequestDelegate _next;
	private readonly ReturnAspNetCoreOptions _options;

	public ReturnResponseMiddleware(RequestDelegate next, ReturnAspNetCoreOptions options)
	{
		_next = next;
		_options = options;
	}

	public async Task InvokeAsync(HttpContext context)
	{
		await _next(context);

		if (context.Response.HasStarted)
			return;

		if (context.Items["ReturnResult"] is IReturn result)
		{
			await WriteReturnResponseAsync(context, result);
		}
	}

	internal static async Task WriteReturnResponseAsync(HttpContext context, IReturn result, ReturnAspNetCoreOptions? options = null)
	{
		var statusCode = result.Status ? (options?.DefaultSuccessStatusCode ?? 200) : (options?.DefaultErrorStatusCode ?? 500);

		if (result.Severity == Severity.Warning)
			statusCode = 200;
		else if (result.Severity == Severity.Critical)
			statusCode = 503;

		var response = result.ToResponse();

		if (result is IReturn<object> typed && typed.Data is not null)
		{
			response["data"] = typed.Data;
		}

		context.Response.StatusCode = statusCode;
		context.Response.ContentType = "application/json";

		var jsonOpts = new JsonSerializerOptions
		{
			PropertyNamingPolicy = options?.CamelCaseJson == false ? null : JsonNamingPolicy.CamelCase,
			WriteIndented = false
		};

		var json = JsonSerializer.Serialize(response, jsonOpts);
		await context.Response.WriteAsync(json);
	}
}
