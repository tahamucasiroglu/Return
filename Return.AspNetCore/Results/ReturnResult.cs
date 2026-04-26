#pragma warning disable CS1591
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Return.Abstract;
using Return.Extensions;

namespace Return.AspNetCore.Results;

/// <summary>
/// [TR] IReturn donen controller acton'larinin otomatik JSON serialization yapmasini saglar.
/// Kullanim: [HttpGet] public ReturnResult GetUser(int id) => Result.Ok(user);
/// <para></para>
/// [EN] Enables automatic JSON serialization for controller actions returning IReturn.
/// Usage: [HttpGet] public ReturnResult GetUser(int id) => Result.Ok(user);
/// </summary>
public class ReturnResult : IActionResult
{
	private readonly IReturn _result;
	private readonly int? _statusCode;

	public ReturnResult(IReturn result, int? statusCode = null)
	{
		_result = result;
		_statusCode = statusCode;
	}

	public Task ExecuteResultAsync(ActionContext context)
	{
		var response = context.HttpContext.Response;

		if (response.HasStarted)
			return Task.CompletedTask;

		var statusCode = _statusCode ?? GetStatusCode(_result);

		var json = _result.ToResponse();

		response.StatusCode = statusCode;
		response.ContentType = "application/json";

		var jsonOpts = new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
			WriteIndented = false
		};

		return response.WriteAsync(JsonSerializer.Serialize(json, jsonOpts));
	}

	internal static int GetStatusCode(IReturn result)
	{
		return result.Severity switch
		{
			Severity.Success => 200,
			Severity.Warning => 200,
			Severity.Error => 500,
			Severity.Critical => 503,
			_ => result.Status ? 200 : 500
		};
	}
}
