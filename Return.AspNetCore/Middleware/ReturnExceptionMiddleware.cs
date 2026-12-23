#pragma warning disable CS1591
using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Return.Abstract;
using Return.Factory;
using Return.Localization;

namespace Return.AspNetCore.Middleware;

/// <summary>
/// [TR] Pipeline'daki exception'lari yakalar, loglar ve IReturn formatinda JSON doner.
/// Istemcinin iptal ettigi istek hata sayilmaz (499). Yanit baslamissa exception'a dokunmaz.
/// <para></para>
/// [EN] Catches exceptions in the pipeline, logs them and returns IReturn-formatted JSON.
/// A request aborted by the client is not treated as an error (499). Leaves the exception alone once the response has started.
/// </summary>
public class ReturnExceptionMiddleware
{
	private const int ClientClosedRequest = 499;

	// İçeriğe ve önbelleğe ait başlıklar. Güvenlik ve CORS başlıkları hata yanıtında da kalmalı.
	private static readonly string[] _contentHeaders =
	{
		"Content-Length", "Content-Encoding", "Content-Range", "Content-Disposition",
		"ETag", "Last-Modified", "Expires", "Cache-Control"
	};

	private readonly RequestDelegate _next;
	private readonly ReturnAspNetCoreOptions _options;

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
		catch (Exception ex) when (ex is OperationCanceledException or IOException && context.RequestAborted.IsCancellationRequested)
		{
			if (!context.Response.HasStarted)
				context.Response.StatusCode = ClientClosedRequest;
		}
		catch (Exception ex) when (!context.Response.HasStarted)
		{
			await HandleExceptionAsync(context, ex);
		}
	}

	private Task HandleExceptionAsync(HttpContext context, Exception exception)
	{
		var logger = (context.RequestServices?.GetService(typeof(ILoggerFactory)) as ILoggerFactory)
			?.CreateLogger(typeof(ReturnExceptionMiddleware).FullName!);
		logger?.LogError(exception, "Unhandled exception: {Method} {Path}", context.Request.Method, context.Request.Path);

		var result = Guard(() => _options.CustomExceptionMapper?.Invoke(exception), logger)
			?? Result.Critical(GetMessage(exception), exception);
		var statusCode = Guard(() => _options.StatusCodeMapper?.Invoke(exception, result), logger)
			?? (exception as BadHttpRequestException)?.StatusCode
			?? ReturnResponseWriter.FromErrorCode(result, _options)
			?? _options.DefaultErrorStatusCode;

		var body = ReturnResponseWriter.BuildBody(result);

		if (_options.AddTraceIdToResponse && !string.IsNullOrEmpty(context.TraceIdentifier))
			body.TryAdd("traceId", context.TraceIdentifier);

		if (_options.IncludeExceptionDetails)
		{
			body["exception"] = exception.Message;
			if (_options.IncludeStackTrace)
				body["stackTrace"] = exception.StackTrace;
		}

		ResetResponse(context.Response);
		return ReturnResponseWriter.WriteAsync(context, statusCode, body, _options);
	}

	// Exception iletisi sunucu, tablo ya da dosya yolu içerebilir; istenmedikçe istemciye gitmez.
	private string GetMessage(Exception exception) => _options.IncludeExceptionDetails
		? exception.Message
		: ReturnLocalization.Resolve((int)ReturnErrorCode.Unknown) ?? "An unknown error occurred";

	// Kullanıcı kodundaki hata asıl exception'ın yanıtını engellemesin.
	private static T? Guard<T>(Func<T?> mapper, ILogger? logger)
	{
		try
		{
			return mapper();
		}
		catch (Exception ex)
		{
			logger?.LogError(ex, "A mapper configured in ReturnAspNetCoreOptions threw; the default response is used");
			return default;
		}
	}

	private static void ResetResponse(HttpResponse response)
	{
		foreach (var header in _contentHeaders)
			response.Headers.Remove(header);
		response.Headers["Cache-Control"] = "no-cache, no-store";

		if (response.Body.CanSeek)
			response.Body.SetLength(0);
	}
}
