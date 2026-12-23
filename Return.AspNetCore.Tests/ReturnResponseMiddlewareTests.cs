using Microsoft.AspNetCore.Http;
using Return.Abstract;
using Return.AspNetCore.Middleware;
using Return.Extensions;
using Return.Factory;

namespace Return.AspNetCore.Tests;

public class ReturnResponseMiddlewareTests
{
	private static async Task<DefaultHttpContext> Run(IReturn result, ReturnAspNetCoreOptions? options = null)
	{
		var context = TestHttp.NewContext();
		await new ReturnResponseMiddleware(c => { c.Items["ReturnResult"] = result; return Task.CompletedTask; }, options ?? new()).InvokeAsync(context);
		return context;
	}

	[Fact]
	public async Task Options_Are_Applied()
	{
		Assert.Equal(400, (await Run(Result.Fail("x"), new() { DefaultErrorStatusCode = 400 })).Response.StatusCode);
		Assert.Equal(202, (await Run(Result.Warn("x"), new() { DefaultSuccessStatusCode = 202 })).Response.StatusCode);
		Assert.Contains("\"Name\":\"a\"", (await Run(Result.Ok().WithContext("k", new User("a")), new() { CamelCaseJson = false })).BodyText());
		Assert.Equal((204, ""), await StatusAndBody(Result.Ok(), new() { DefaultSuccessStatusCode = 204 }));

		static async Task<(int, string)> StatusAndBody(IReturn result, ReturnAspNetCoreOptions options)
		{
			var context = await Run(result, options);
			return (context.Response.StatusCode, context.BodyText());
		}
	}

	[Fact]
	public async Task Default_Status_Codes_Are_Unchanged()
	{
		foreach (var (result, status) in new[] { (Result.Ok(), 200), (Result.Warn("x"), 200), (Result.Fail("x"), 500), (Result.Critical("x"), 503) })
			Assert.Equal(status, (await Run(result)).Response.StatusCode);
	}

	[Fact]
	public async Task Data_Is_Written()
	{
		Assert.Equal("a", (await Run(Result.Ok(new User("a")))).BodyJson().GetProperty("data").GetProperty("name").GetString());
	}
}
