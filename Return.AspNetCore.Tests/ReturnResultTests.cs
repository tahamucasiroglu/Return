using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Routing;
using Return.Abstract;
using Return.AspNetCore.Results;
using Return.Factory;

namespace Return.AspNetCore.Tests;

public class ReturnResultTests
{
	private static async Task<DefaultHttpContext> Execute(IActionResult result)
	{
		var context = TestHttp.NewContext();
		await result.ExecuteResultAsync(new ActionContext(context, new RouteData(), new ActionDescriptor()));
		return context;
	}

	// ---- Veri kaybı ----

	[Fact]
	public async Task Non_Generic_ReturnResult_Writes_The_Data()
	{
		var body = (await Execute(new ReturnResult(Result.Ok(new User("a"))))).BodyJson();

		Assert.Equal("a", body.GetProperty("data").GetProperty("name").GetString());
	}

	[Fact]
	public async Task Result_Without_Data_Has_No_Data_Field()
	{
		Assert.False((await Execute(new ReturnResult(Result.Ok()))).BodyJson().TryGetProperty("data", out _));
	}

	// Aynı sonuç ReturnResult<User> ile dönünce "data": null yazılıyor; istemci iki biçim görmemeli.
	[Fact]
	public async Task Generic_Result_Has_The_Same_Body_In_Both_ReturnResult_Types()
	{
		var error = Result.Fail<User>("yok");

		var nonGeneric = (await Execute(new ReturnResult(error))).BodyText();

		Assert.Contains("\"data\":null", nonGeneric);
		Assert.Equal((await Execute(new ReturnResult<User>(error))).BodyText(), nonGeneric);
	}

	// ---- Minimal API ----

	[Fact]
	public async Task ReturnResult_Works_In_Minimal_Api()
	{
		var (app, client, _) = await TestHttp.StartAsync(null, app =>
		{
			app.MapGet("/kritik", () => new ReturnResult<User>(Result.Critical<User>("yok")));
			app.MapGet("/tamam", () => new ReturnResult(Result.Ok(new User("a"))));
		});
		await using (app)
		{
			var critical = await client.GetAsync("/kritik");
			Assert.Equal(503, (int)critical.StatusCode);
			Assert.Contains("\"message\":\"yok\"", await critical.Content.ReadAsStringAsync());
			Assert.Contains("\"data\":{\"name\":\"a\"}", await client.GetStringAsync("/tamam"));
		}
	}

	// ---- Gövdesiz durum kodları ----

	[Theory]
	[InlineData(204)]
	[InlineData(205)]
	[InlineData(304)]
	public async Task Bodyless_Status_Codes_Have_No_Body(int statusCode)
	{
		foreach (var result in new IActionResult[] { new ReturnResult(Result.Ok(), statusCode), new ReturnResult<int>(Result.Ok(1), statusCode) })
		{
			var context = await Execute(result);

			Assert.Equal((statusCode, "", null), (context.Response.StatusCode, context.BodyText(), context.Response.ContentType));
		}
	}

	// ---- Değişmemesi gereken 2.0 davranışı ----

	[Fact]
	public async Task Default_Status_Codes_And_Body_Are_Unchanged()
	{
		var cases = new (IReturn Result, int Status)[]
		{
			(Result.Ok("m"), 200), (Result.Warn("m"), 200), (Result.Fail("m"), 500), (Result.Critical("m"), 503),
			(Result.Fail(ReturnErrorCode.NotFound), 500)
		};
		foreach (var (result, status) in cases)
			Assert.Equal(status, (await Execute(new ReturnResult(result))).Response.StatusCode);

		var context = await Execute(new ReturnResult<User>(Result.Fail<User>("yok")));
		Assert.Equal("{\"status\":false,\"message\":\"yok\",\"errorCode\":null,\"severity\":\"Error\",\"data\":null}", context.BodyText());
		Assert.Equal("application/json", context.Response.ContentType);
	}
}
