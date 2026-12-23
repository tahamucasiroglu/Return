using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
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

	public static Task WriteResultAsync(HttpContext context, IReturn result, Dictionary<string, object?> body, ReturnAspNetCoreOptions options, int? statusCode = null) =>
		WriteAsync(context, statusCode ?? GetStatusCode(result, options), body, options);

	public static Dictionary<string, object?> BuildBody(IReturn result)
	{
		var body = result.ToResponse();
		if (result.TryGetData(out var data) && data is not null)
			body["data"] = data;
		return body;
	}

	public static Task WriteAsync(HttpContext context, int statusCode, Dictionary<string, object?> body, ReturnAspNetCoreOptions options)
	{
		var response = context.Response;

		// Bu kodlarda gövde yasaktır; Kestrel yazmaya kalkınca istisna fırlatır.
		if (statusCode is StatusCodes.Status204NoContent or StatusCodes.Status205ResetContent or StatusCodes.Status304NotModified)
		{
			response.StatusCode = statusCode;
			return Task.CompletedTask;
		}

		var json = JsonSerializer.Serialize(body, options.CamelCaseJson ? _camelCase : _asDeclared);
		response.StatusCode = statusCode;
		response.ContentType = "application/json";
		return response.WriteAsync(json);
	}

	private static int GetStatusCode(IReturn result, ReturnAspNetCoreOptions options) => result.Severity switch
	{
		Severity.Critical => StatusCodes.Status503ServiceUnavailable,
		Severity.Warning => options.DefaultSuccessStatusCode,
		_ => result.Status ? options.DefaultSuccessStatusCode : options.DefaultErrorStatusCode
	};
}
