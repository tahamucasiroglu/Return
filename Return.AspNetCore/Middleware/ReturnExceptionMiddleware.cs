#pragma warning disable CS1591
using System;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Return.Abstract;
using Return.Extensions;
using Return.Factory;

namespace Return.AspNetCore.Middleware;

/// <summary>
/// [TR] Pipeline'daki exception'lari yakalar, IReturn formatinda JSON doner.
/// <para></para>
/// [EN] Catches exceptions in the pipeline, returns IReturn-formatted JSON.
/// </summary>
public class ReturnExceptionMiddleware
{
	private readonly RequestDelegate _next;
	private readonly ReturnAspNetCoreOptions _options;
	private static readonly JsonSerializerOptions _jsonOpts = new()
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		WriteIndented = false
	};

	public ReturnExceptionMiddleware(RequestDelegate next, ReturnAspNetCoreOptions options)
	{
		_next = next;
		_options = options;
	}

	public async Task InvokeAsync(HttpContext context)
	{
		try
		{
			await _next(context);
		}
		catch (Exception ex)
		{
			await HandleExceptionAsync(context, ex);
		}
	}

	private async Task HandleExceptionAsync(HttpContext context, Exception exception)
	{
		IReturn result;

		if (_options.CustomExceptionMapper != null)
		{
			result = _options.CustomExceptionMapper(exception);
		}
		else
		{
			result = Result.Critical(exception.Message);
		}

		if (_options.AddTraceIdToResponse)
		{
			var traceId = context.TraceIdentifier;
			if (!string.IsNullOrEmpty(traceId))
				result = result.WithTraceId(traceId);
		}

		var response = result.ToResponse();

		if (_options.IncludeExceptionDetails && exception != null)
		{
			response["exception"] = exception.Message;
			if (_options.IncludeStackTrace)
				response["stackTrace"] = exception.StackTrace;
		}

		context.Response.StatusCode = _options.DefaultErrorStatusCode;
		context.Response.ContentType = "application/json";

		var json = JsonSerializer.Serialize(response, _jsonOpts);
		await context.Response.WriteAsync(json);
	}
}
