#pragma warning disable CS1591
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Return.Abstract;
using Return.Extensions;

namespace Return.AspNetCore.Results;

/// <summary>
/// [TR] IReturn sonucunu JSON yanit olarak yazar; controller action'larinda ve minimal API'de kullanilir.
/// Kullanim: [HttpGet] public ReturnResult GetUser(int id) => new ReturnResult(Result.Ok(user));
/// <para></para>
/// [EN] Writes an IReturn as a JSON response; works in controller actions and in minimal APIs.
/// Usage: [HttpGet] public ReturnResult GetUser(int id) => new ReturnResult(Result.Ok(user));
/// </summary>
public class ReturnResult : IActionResult, IResult
{
	private readonly IReturn _result;
	private readonly int? _statusCode;

	public ReturnResult(IReturn result, int? statusCode = null)
	{
		_result = result;
		_statusCode = statusCode;
	}

	public Task ExecuteResultAsync(ActionContext context) => WriteAsync(context.HttpContext, isMvc: true);

	public Task ExecuteAsync(HttpContext httpContext) => WriteAsync(httpContext, isMvc: false);

	private Task WriteAsync(HttpContext context, bool isMvc)
	{
		if (context.Response.HasStarted)
			return Task.CompletedTask;

		var options = ReturnResponseWriter.ResolveOptions(context.RequestServices);
		var statusCode = _statusCode ?? ReturnResponseWriter.GetStatusCode(_result, options);

		return ReturnResponseWriter.WriteAsync(context, statusCode, ReturnResponseWriter.BuildBody(_result), options, isMvc);
	}
}
