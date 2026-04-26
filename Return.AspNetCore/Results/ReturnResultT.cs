#pragma warning disable CS1591
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Return.Abstract;
using Return.Extensions;

namespace Return.AspNetCore.Results;

/// <summary>
/// [TR] IReturn&lt;T&gt; donen controller action'larinin otomatik JSON serialization yapmasini saglar.
/// Data alanini otomatik ekler.
/// <para></para>
/// [EN] Enables automatic JSON serialization for controller actions returning IReturn&lt;T&gt;.
/// Automatically includes the data field.
/// </summary>
public class ReturnResult<T> : IActionResult
{
	private readonly IReturn<T> _result;
	private readonly int? _statusCode;

	public ReturnResult(IReturn<T> result, int? statusCode = null)
	{
		_result = result;
		_statusCode = statusCode;
	}

	public Task ExecuteResultAsync(ActionContext context)
	{
		var response = context.HttpContext.Response;

		if (response.HasStarted)
			return Task.CompletedTask;

		var statusCode = _statusCode ?? ReturnResult.GetStatusCode(_result);

		var json = _result.ToResponse();
		if (_result.IsDataNotNull)
			json["data"] = _result.Data;

		response.StatusCode = statusCode;
		response.ContentType = "application/json";

		var jsonOpts = new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
			WriteIndented = false
		};

		return response.WriteAsync(JsonSerializer.Serialize(json, jsonOpts));
	}
}
