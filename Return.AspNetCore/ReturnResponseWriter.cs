using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Return.Abstract;
using Return.Extensions;

namespace Return.AspNetCore;

/// <summary>
/// [TR] Middleware'lerin ve ReturnResult'ın ortak JSON yazıcısı.
/// <para></para>
/// [EN] JSON writer shared by the middlewares and ReturnResult.
/// </summary>
internal static class ReturnResponseWriter
{
	// Seçenek nesnesi tip üst verisini önbellekler; her istekte yenisi kurulursa bu iş baştan yapılır.
	private static readonly JsonSerializerOptions _camelCase = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
	private static readonly JsonSerializerOptions _asDeclared = new();
	private static readonly ReturnAspNetCoreOptions _defaults = new();

	/// <summary>AddReturnAspNetCore ile kaydedilen seçenekler, yoksa varsayılanlar.</summary>
	public static ReturnAspNetCoreOptions ResolveOptions(IServiceProvider? services) =>
		Resolve<ReturnAspNetCoreOptions>(services) ?? _defaults;

	public static Dictionary<string, object?> BuildBody(IReturn result)
	{
		var body = result.ToResponse();

		// ReturnResult<T> ile aynı biçim: IReturn<T>'nin verisi yoksa "data": null yazılır.
		if (result.TryGetData(out var data))
			body["data"] = data;
		return body;
	}

	public static int GetStatusCode(IReturn result, ReturnAspNetCoreOptions options) => result.Severity switch
	{
		Severity.Critical => StatusCodes.Status503ServiceUnavailable,
		Severity.Warning => options.DefaultSuccessStatusCode,
		_ when result.Status => options.DefaultSuccessStatusCode,
		_ => FromErrorCode(result, options) ?? options.DefaultErrorStatusCode
	};

	/// <summary>MapErrorCodeToStatusCode kapalıysa ya da kodun HTTP karşılığı yoksa null.</summary>
	public static int? FromErrorCode(IReturn result, ReturnAspNetCoreOptions options)
	{
		if (!options.MapErrorCodeToStatusCode || result.ErrorCode is not { } errorCode || result.Severity != Severity.Error)
			return null;

		return (ReturnErrorCode)errorCode switch
		{
			ReturnErrorCode.NotFound => StatusCodes.Status404NotFound,
			ReturnErrorCode.AlreadyExists or ReturnErrorCode.Conflict => StatusCodes.Status409Conflict,
			ReturnErrorCode.ValidationError or ReturnErrorCode.InvalidFormat
				or ReturnErrorCode.InvalidRange or ReturnErrorCode.RequiredFieldMissing => StatusCodes.Status400BadRequest,
			ReturnErrorCode.Unauthorized or ReturnErrorCode.TokenExpired => StatusCodes.Status401Unauthorized,
			ReturnErrorCode.Forbidden => StatusCodes.Status403Forbidden,
			ReturnErrorCode.Timeout => StatusCodes.Status504GatewayTimeout,
			ReturnErrorCode.ServiceUnavailable => StatusCodes.Status503ServiceUnavailable,
			_ => null
		};
	}

	public static Task WriteAsync(HttpContext context, int statusCode, Dictionary<string, object?> body, ReturnAspNetCoreOptions options, bool isMvc = false)
	{
		var response = context.Response;

		// Bu kodlarda gövde yasaktır; Kestrel yazmaya kalkınca istisna fırlatır.
		if (statusCode is StatusCodes.Status204NoContent or StatusCodes.Status205ResetContent or StatusCodes.Status304NotModified)
		{
			response.StatusCode = statusCode;
			return Task.CompletedTask;
		}

		var json = JsonSerializer.Serialize(body, GetJsonOptions(context.RequestServices, options, isMvc));
		response.StatusCode = statusCode;
		response.ContentType = "application/json";
		return response.WriteAsync(json);
	}

	private static JsonSerializerOptions GetJsonOptions(IServiceProvider? services, ReturnAspNetCoreOptions options, bool isMvc)
	{
		var application = !options.UseApplicationJsonOptions ? null
			: isMvc ? Resolve<Microsoft.AspNetCore.Mvc.JsonOptions>(services)?.JsonSerializerOptions
			: Resolve<Microsoft.AspNetCore.Http.Json.JsonOptions>(services)?.SerializerOptions;

		return application ?? (options.CamelCaseJson ? _camelCase : _asDeclared);
	}

	private static T? Resolve<T>(IServiceProvider? services) where T : class =>
		(services?.GetService(typeof(IOptions<T>)) as IOptions<T>)?.Value;
}
