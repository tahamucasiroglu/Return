#pragma warning disable CS1591
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Return.Abstract;
using Return.Extensions;

namespace Return.AspNetCore.Results;

/// <summary>
/// [TR] IReturn&lt;T&gt; sonucunu JSON yanit olarak yazar; controller action'larinda ve minimal API'de kullanilir.
/// "data" alani her zaman bulunur, veri yoksa null olur.
/// <para></para>
/// [EN] Writes an IReturn&lt;T&gt; as a JSON response; works in controller actions and in minimal APIs.
/// The "data" field is always present and is null when there is no data.
/// </summary>
public class ReturnResult<T> : IActionResult, IResult
{
	private readonly IReturn<T> _result;
	private readonly int? _statusCode;

	public ReturnResult(IReturn<T> result, int? statusCode = null)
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

		// Verisi olmayan sonuçta da "data": null yazılır; istemci alanın hep var olduğuna güvenebilir.
		return ReturnResponseWriter.WriteAsync(context, statusCode, _result.ToResponse(), options, isMvc);
	}
}
