using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Logging;
using Return.Abstract;
using Return.AspNetCore.Extensions;
using Return.AspNetCore.Middleware;
using Return.Concrete;
using Return.Extensions;
using Return.Factory;
using Return.Hooks;
using Return.Structs;

namespace Return.AspNetCore.Tests;

public class ReturnExceptionMiddlewareTests
{
	private static async Task<DefaultHttpContext> Run(Exception exception, ReturnAspNetCoreOptions? options = null, Action<HttpContext>? before = null)
	{
		var context = TestHttp.NewContext();
		await new ReturnExceptionMiddleware(c => { before?.Invoke(c); throw exception; }, options ?? new()).InvokeAsync(context);
		return context;
	}

	// ---- İleti sızıntısı ----

	[Fact]
	public async Task Exception_Message_Does_Not_Reach_The_Client_By_Default()
	{
		var context = await Run(new Exception("GIZLI-sunucu"));

		Assert.Equal(500, context.Response.StatusCode);
		Assert.DoesNotContain("GIZLI-sunucu", context.BodyText());
		Assert.False(string.IsNullOrEmpty(context.BodyJson().GetProperty("message").GetString()));
		Assert.Equal("Critical", context.BodyJson().GetProperty("severity").GetString());
	}

	[Fact]
	public async Task Exception_Message_Is_Included_When_Asked()
	{
		var body = (await Run(new Exception("GIZLI-sunucu"), new() { IncludeExceptionDetails = true })).BodyJson();

		Assert.Equal("GIZLI-sunucu", body.GetProperty("message").GetString());
		Assert.Equal("GIZLI-sunucu", body.GetProperty("exception").GetString());
	}

	// ---- Loglama ----

	[Fact]
	public async Task Exception_Is_Logged_Once_And_Attached_To_The_Result()
	{
		var logs = new LogSink();
		var exception = new InvalidOperationException("asıl");
		var seen = new List<IReturn>();
		void Capture(IReturn r) => seen.Add(r);

		ReturnHooks.OnCreated += Capture;
		try
		{
			await Run(exception, before: c => c.RequestServices = new SingleServiceProvider(typeof(ILoggerFactory), logs));
		}
		finally { ReturnHooks.OnCreated -= Capture; }

		var entry = Assert.Single(logs.Entries);
		Assert.Equal(LogLevel.Error, entry.Level);
		Assert.Same(exception, entry.Exception);
		Assert.Same(exception, Assert.Single(seen).Exception);
	}

	// ---- Başlamış yanıt ----

	[Fact]
	public async Task Original_Exception_Is_Kept_When_The_Response_Has_Started()
	{
		var context = TestHttp.NewContext();
		context.Features.Set<IHttpResponseFeature>(new StartedResponseFeature());
		var original = new IOException("asıl");

		var thrown = await Assert.ThrowsAsync<IOException>(() =>
			new ReturnExceptionMiddleware(_ => throw original, new()).InvokeAsync(context));

		Assert.Same(original, thrown);
	}

	// ---- Önceki başlıklar ----

	[Fact]
	public async Task Content_And_Cache_Headers_Are_Cleared_But_Security_Headers_Stay()
	{
		var context = await Run(new Exception(), before: c =>
		{
			c.Response.Headers["Cache-Control"] = "public,max-age=3600";
			c.Response.Headers["ETag"] = "\"1\"";
			c.Response.Headers["Content-Encoding"] = "gzip";
			c.Response.Headers["X-Frame-Options"] = "DENY";
			c.Response.ContentLength = 10;
			c.Response.Body.Write("yarım"u8);
		});

		Assert.Equal("no-cache, no-store", context.Response.Headers["Cache-Control"]);
		Assert.False(context.Response.Headers.ContainsKey("ETag"));
		Assert.False(context.Response.Headers.ContainsKey("Content-Encoding"));
		Assert.NotEqual(10, context.Response.ContentLength);
		Assert.Equal("DENY", context.Response.Headers["X-Frame-Options"]);
		Assert.False(context.BodyJson().GetProperty("status").GetBoolean());
	}

	[Fact]
	public async Task Stale_Content_Length_Does_Not_Break_The_Response_On_Kestrel()
	{
		var (app, client, _) = await TestHttp.StartAsync(null, app =>
		{
			app.UseReturnExceptionHandler();
			app.MapGet("/", (HttpContext c) => { c.Response.ContentLength = 10; throw new Exception(); });
		});
		await using (app)
		{
			var response = await client.GetAsync("/");

			Assert.Equal(500, (int)response.StatusCode);
			Assert.Contains("\"severity\":\"Critical\"", await response.Content.ReadAsStringAsync());
		}
	}

	// ---- İstemci iptali ----

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task Client_Abort_Is_Not_A_Critical_Error(bool cancelled)
	{
		var created = 0;
		void Count(IReturn _) => created++;

		ReturnHooks.OnCreated += Count;
		try
		{
			var context = await Run(cancelled ? new OperationCanceledException() : new IOException(),
				before: c => c.RequestAborted = new CancellationToken(canceled: true));

			Assert.Equal((499, "", 0), (context.Response.StatusCode, context.BodyText(), created));
		}
		finally { ReturnHooks.OnCreated -= Count; }
	}

	[Fact]
	public async Task Cancellation_Without_Client_Abort_Is_Still_An_Error()
	{
		Assert.Equal(500, (await Run(new OperationCanceledException())).Response.StatusCode);
	}

	// ---- Durum kodu ----

	[Fact]
	public async Task BadHttpRequest_Keeps_Its_Own_Status_Code()
	{
		Assert.Equal(413, (await Run(new BadHttpRequestException("x", 413))).Response.StatusCode);
	}

	[Fact]
	public async Task StatusCodeMapper_Chooses_The_Status_Code()
	{
		var options = new ReturnAspNetCoreOptions { StatusCodeMapper = (ex, _) => ex is KeyNotFoundException ? 404 : null };

		Assert.Equal(404, (await Run(new KeyNotFoundException(), options)).Response.StatusCode);
		Assert.Equal(500, (await Run(new Exception(), options)).Response.StatusCode);
		Assert.Equal(500, (await Run(new Exception(), new() { StatusCodeMapper = (_, _) => throw new FormatException() })).Response.StatusCode);
	}

	[Fact]
	public async Task Mapped_ErrorCode_Is_Used_When_Enabled()
	{
		ReturnAspNetCoreOptions Options(bool map) => new()
		{
			CustomExceptionMapper = _ => Result.Fail(ReturnErrorCode.NotFound),
			MapErrorCodeToStatusCode = map
		};

		Assert.Equal(404, (await Run(new Exception(), Options(true))).Response.StatusCode);
		Assert.Equal(500, (await Run(new Exception(), Options(false))).Response.StatusCode);
	}

	// ---- Eşleyicinin verisi, TraceId ve eşleyici hataları ----

	[Fact]
	public async Task Mapped_Result_Keeps_Its_Data_And_TraceId()
	{
		var body = (await Run(new Exception(), new()
		{
			CustomExceptionMapper = _ => new ErrorReturn<User>(new User("a"), "m").WithTraceId("w3c-1")
		})).BodyJson();

		Assert.Equal("w3c-1", body.GetProperty("traceId").GetString());
		Assert.Equal("a", body.GetProperty("data").GetProperty("name").GetString());
	}

	[Fact]
	public async Task TraceId_Is_Written_For_Struct_Results()
	{
		var body = (await Run(new Exception(), new() { CustomExceptionMapper = _ => new CriticalReturnStruct("x") })).BodyJson();

		Assert.Equal("http-1", body.GetProperty("traceId").GetString());
	}

	[Fact]
	public async Task Faulty_Mapper_Falls_Back_To_The_Default_Response()
	{
		foreach (var mapper in new Func<Exception, IReturn>[] { _ => null!, _ => throw new FormatException("eşleyici") })
		{
			var context = await Run(new Exception("asıl"), new() { CustomExceptionMapper = mapper });

			Assert.Equal(500, context.Response.StatusCode);
			Assert.Equal("Critical", context.BodyJson().GetProperty("severity").GetString());
		}
	}
}
