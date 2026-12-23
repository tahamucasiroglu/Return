using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Return.Abstract;
using Return.AspNetCore.Extensions;
using Return.AspNetCore.Middleware;
using Return.AspNetCore.Results;
using Return.Factory;

namespace Return.AspNetCore.Tests;

public enum Color { Red, Blue }

public sealed record Item(string Title, Color Color);

public sealed class Node
{
	public Node? Self { get; set; }
}

[Route("test")]
public class TestController : ControllerBase
{
	[HttpGet("hata")] public IReturn<User> Error() => Result.Fail<User>("yok");
	[HttpGet("yok")] public ActionResult<IReturn<User>> Missing() => NotFound(Result.Fail<User>("yok"));
	[HttpGet("tamam")] public IReturn<User> Success() => Result.Ok(new User("a"));
	[HttpGet("istisna")] public IReturn Thrown() => Result.Try(() => throw new InvalidOperationException("x"));
	[HttpGet("yeni")] public IActionResult New() => CreatedAtAction(nameof(Success), Result.Ok(new User("a")));
	[HttpGet("duz")] public User Plain() => new("a");
	[HttpGet("item")] public ReturnResult<Item> Item() => new(Result.Ok(new Item("t", Color.Blue)));
	[HttpGet("dongu")] public ReturnResult<Node> Cycle() { var node = new Node(); node.Self = node; return new(Result.Ok(node)); }
}

public class ReturnAspNetCoreServicesTests
{
	// ---- Hata kodu -> HTTP durum kodu ----

	private static async Task<int> Status(IResult result, Action<ReturnAspNetCoreOptions>? configure)
	{
		var services = new ServiceCollection();
		if (configure is not null)
			services.AddReturnAspNetCore(configure);

		var context = TestHttp.NewContext();
		context.RequestServices = services.BuildServiceProvider();
		await result.ExecuteAsync(context);
		return context.Response.StatusCode;
	}

	[Theory]
	[InlineData(1001, 404)]
	[InlineData(1002, 409)]
	[InlineData(5003, 409)]
	[InlineData(2001, 400)]
	[InlineData(2002, 400)]
	[InlineData(2003, 400)]
	[InlineData(2004, 400)]
	[InlineData(3001, 401)]
	[InlineData(3003, 401)]
	[InlineData(3002, 403)]
	[InlineData(4003, 504)]
	[InlineData(4004, 503)]
	[InlineData(7777, 500)]
	public async Task ErrorCode_Is_Mapped_Only_When_Enabled(int errorCode, int expected)
	{
		var result = new ReturnResult<User>(Result.Fail<User>(errorCode, "m"));

		Assert.Equal(expected, await Status(result, o => o.MapErrorCodeToStatusCode = true));
		Assert.Equal(500, await Status(result, _ => { }));
		Assert.Equal(500, await Status(result, null));
	}

	[Fact]
	public async Task Explicit_Status_Code_And_Critical_And_Success_Are_Not_Mapped()
	{
		static void Map(ReturnAspNetCoreOptions o) => o.MapErrorCodeToStatusCode = true;

		Assert.Equal(410, await Status(new ReturnResult<User>(Result.Fail<User>(ReturnErrorCode.NotFound), 410), Map));
		Assert.Equal(503, await Status(new ReturnResult(Result.Critical("x")), Map));
		Assert.Equal(200, await Status(new ReturnResult(Result.Warn(ReturnErrorCode.NotFound)), Map));
	}

	// ---- DI'daki seçenekler ----

	[Fact]
	public async Task Middlewares_Use_Registered_Options_Unless_Configured_In_Place()
	{
		var (app, client, _) = await TestHttp.StartAsync(
			b => b.Services.AddReturnAspNetCore(o => { o.DefaultErrorStatusCode = 418; o.MapErrorCodeToStatusCode = true; }),
			app =>
			{
				app.UseReturnExceptionHandler();
				app.UseReturnResponse();
				app.MapGet("/firlat", (HttpContext _) => { throw new Exception(); });
				app.MapGet("/kod", (HttpContext c) => { c.Items[ReturnResponseMiddleware.ItemKey] = Result.Fail(ReturnErrorCode.NotFound); });
				app.Map("/yerinde", branch => branch
					.UseReturnExceptionHandler(o => o.IncludeExceptionDetails = true)
					.Run(_ => throw new Exception()));
			});
		await using (app)
		{
			Assert.Equal(418, (int)(await client.GetAsync("/firlat")).StatusCode);
			Assert.Equal(404, (int)(await client.GetAsync("/kod")).StatusCode);
			Assert.Equal(500, (int)(await client.GetAsync("/yerinde")).StatusCode);
			Assert.False(app.Services.GetRequiredService<IOptions<ReturnAspNetCoreOptions>>().Value.IncludeExceptionDetails);
		}
	}

	// ---- MVC süzgeci ----

	private static Task<(WebApplication App, HttpClient Client, LogSink Logs)> StartMvc(Action<IMvcBuilder> configure, Action<ReturnAspNetCoreOptions>? options = null) =>
		TestHttp.StartAsync(
			b =>
			{
				configure(b.Services.AddControllers().AddApplicationPart(typeof(TestController).Assembly));
				b.Services.AddReturnAspNetCore(options);
			},
			app => app.MapControllers());

	[Fact]
	public async Task AddReturnResults_Writes_Controller_Results()
	{
		var (app, client, _) = await StartMvc(mvc => mvc.AddReturnResults());
		await using (app)
		{
			var error = await client.GetAsync("/test/hata");
			var body = JsonDocument.Parse(await error.Content.ReadAsStringAsync()).RootElement;
			Assert.Equal(500, (int)error.StatusCode);
			Assert.Equal("yok", body.GetProperty("message").GetString());
			Assert.False(body.TryGetProperty("exception", out _));
			Assert.Equal(JsonValueKind.Null, body.GetProperty("data").ValueKind);

			Assert.Equal(404, (int)(await client.GetAsync("/test/yok")).StatusCode);
			Assert.Contains("\"data\":{\"name\":\"a\"}", await client.GetStringAsync("/test/tamam"));
			Assert.Contains("\"message\":\"x\"", await (await client.GetAsync("/test/istisna")).Content.ReadAsStringAsync());
			Assert.Equal("{\"name\":\"a\"}", await client.GetStringAsync("/test/duz"));
		}
	}

	[Fact]
	public async Task AddReturnResults_Keeps_The_Location_Header_Of_Created()
	{
		var (app, client, _) = await StartMvc(mvc => mvc.AddReturnResults());
		await using (app)
		{
			var created = await client.GetAsync("/test/yeni");

			Assert.Equal(201, (int)created.StatusCode);
			Assert.EndsWith("/test/tamam", created.Headers.Location!.ToString());
			Assert.Contains("\"data\":{\"name\":\"a\"}", await created.Content.ReadAsStringAsync());
		}
	}

	[Fact]
	public async Task Without_The_Filter_Controller_Results_Behave_As_Before()
	{
		var (app, client, _) = await StartMvc(_ => { });
		await using (app)
		{
			var error = await client.GetAsync("/test/hata");

			Assert.Equal(200, (int)error.StatusCode);
			Assert.Contains("\"isDataNull\":true", await error.Content.ReadAsStringAsync());
		}
	}

	// ---- Uygulamanın JSON ayarları ----

	private static void MvcJson(IMvcBuilder mvc) => mvc.AddJsonOptions(o =>
	{
		o.JsonSerializerOptions.PropertyNamingPolicy = null;
		o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
		o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
	});

	[Fact]
	public async Task Application_Json_Options_Are_Used_Only_When_Enabled()
	{
		var (app, client, _) = await StartMvc(MvcJson);
		await using (app)
			Assert.Contains("\"data\":{\"title\":\"t\",\"color\":1}", await client.GetStringAsync("/test/item"));

		(app, client, _) = await StartMvc(MvcJson, o => o.UseApplicationJsonOptions = true);
		await using (app)
		{
			Assert.Contains("\"data\":{\"Title\":\"t\",\"Color\":\"Blue\"}", await client.GetStringAsync("/test/item"));
			Assert.Contains("\"data\":{\"Self\":null}", await client.GetStringAsync("/test/dongu"));
		}
	}

	[Fact]
	public async Task Minimal_Api_Uses_Http_Json_Options_When_Enabled()
	{
		var (app, client, _) = await TestHttp.StartAsync(
			b =>
			{
				b.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
				b.Services.AddReturnAspNetCore(o => o.UseApplicationJsonOptions = true);
			},
			app => app.MapGet("/", () => new ReturnResult<Item>(Result.Ok(new Item("t", Color.Blue)))));
		await using (app)
			Assert.Contains("\"data\":{\"title\":\"t\",\"color\":\"Blue\"}", await client.GetStringAsync("/"));
	}

	[Fact]
	public async Task Bodyless_Response_Works_On_Kestrel()
	{
		var (app, client, logs) = await TestHttp.StartAsync(null, app => app.MapDelete("/", () => new ReturnResult(Result.Ok(), 204)));
		await using (app)
		{
			Assert.Equal(204, (int)(await client.DeleteAsync("/")).StatusCode);
			Assert.DoesNotContain(logs.Entries, e => e.Level >= Microsoft.Extensions.Logging.LogLevel.Error);
		}
	}
}
