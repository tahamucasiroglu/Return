#pragma warning disable CS1591
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Return.Abstract;

namespace Return.AspNetCore.Middleware;

/// <summary>
/// [TR] HttpContext.Items[ItemKey] icine konan IReturn'u JSON yanit olarak yazar ve
/// HTTP durum kodunu severity'ye gore belirler. Items'i uygulama doldurur;
/// denetleyiciden donen IReturn icin AddReturnResults kullanin.
/// <para></para>
/// [EN] Writes the IReturn placed in HttpContext.Items[ItemKey] as a JSON response and
/// sets the HTTP status code based on severity. The application fills Items;
/// for an IReturn returned from a controller use AddReturnResults.
/// </summary>
public class ReturnResponseMiddleware
{
	/// <summary>
	/// [TR] Yazilacak sonucun HttpContext.Items anahtari.
	/// <para></para>
	/// [EN] HttpContext.Items key of the result to write.
	/// </summary>
	public const string ItemKey = "ReturnResult";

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

		if (!context.Response.HasStarted && context.Items[ItemKey] is IReturn result)
			await ReturnResponseWriter.WriteAsync(
				context, ReturnResponseWriter.GetStatusCode(result, _options), ReturnResponseWriter.BuildBody(result), _options);
	}
}
