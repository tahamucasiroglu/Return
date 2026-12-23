using System.Diagnostics;
using System.Globalization;
using Microsoft.Extensions.Logging;
using Return.Abstract;
using Return.Extensions;
using Return.Factory;

namespace Return.Logging.Tests;

public class ReturnLoggerFormatTests
{
	private static LogRecord Write(IReturn result, Action<ReturnLoggingOptions>? configure = null, string? customMessage = null)
	{
		var target = new CapturingLogger();
		var options = new ReturnLoggingOptions { EnableAsyncLogging = false, Template = "{Message}" };
		configure?.Invoke(options);
		new ReturnLogger(target, options).Log(result, customMessage, null, null, null);
		return target.Single;
	}

	// ---- Kalıp ----

	[Fact]
	public void Placeholders_Inside_The_Message_Are_Not_Processed()
	{
		const string message = "{Timestamp:Q} {Timestamp:yyyy} {Exception} {Data} {{x}}";

		Assert.Equal(message, Write(Result.Fail(message), customMessage: message).Text);
	}

	[Fact]
	public void Invalid_Timestamp_Format_Falls_Back_And_Unknown_Placeholders_Stay()
	{
		var text = Write(Result.Fail("x"), o => o.Template = "{Timestamp:Q}|{Foo}|{Timestamp}", "m").Text.Split('|');

		foreach (var timestamp in new[] { text[0], text[2] })
			Assert.True(DateTime.TryParseExact(timestamp, "yyyy-MM-dd HH:mm:ss.fff", CultureInfo.CurrentCulture, DateTimeStyles.None, out _), timestamp);
		Assert.Equal("{Foo}", text[1]);
	}

	[Theory]
	[InlineData(LogTemplate.Minimal)]
	[InlineData(LogTemplate.Default)]
	[InlineData(LogTemplate.Detailed)]
	[InlineData(LogTemplate.Compact)]
	public void Built_In_Templates_Are_Fully_Resolved(string template)
	{
		Assert.DoesNotContain("{", Write(Result.Fail("x"), o => o.Template = template).Text);
	}

	[Fact]
	public void Alignment_Is_Applied()
	{
		Assert.Matches(@"^\d{2}:\d{2}:\d{2} \| Error    \| ErrorReturn \| ", Write(Result.Fail("x"), o => o.Template = LogTemplate.Compact).Text);
		Assert.Equal("[   Error]", Write(Result.Fail("x"), o => o.Template = "[{Level,8}]").Text);
	}

	[Fact]
	public void TraceId_And_ErrorCode_Placeholders()
	{
		var result = Result.Fail(6001, "m").WithTraceId("t-1");

		Assert.Equal("t-1/6001", Write(result, o => o.Template = "{TraceId}/{ErrorCode}").Text);
		Assert.Equal("/", Write(Result.Fail("x"), o => o.Template = "{TraceId}/{ErrorCode}").Text);
	}

	// ---- İstisna ----

	private static readonly Exception Error = new InvalidOperationException("db");

	[Fact]
	public void Exception_Is_Visible_With_Default_Options()
	{
		var record = Write(Result.Fail("x", Error), o => o.Template = LogTemplate.Default);

		Assert.EndsWith("Message: x | Exception: InvalidOperationException: db", record.Text);
		Assert.Null(record.Exception);
	}

	[Fact]
	public void Exception_Object_Is_Passed_When_Stack_Trace_Is_Wanted()
	{
		var record = Write(Result.Fail("x", Error), o => { o.Template = LogTemplate.Default; o.IncludeStackTrace = true; });

		Assert.Same(Error, record.Exception);
		Assert.DoesNotContain("db", record.Text);
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void Exception_Is_Written_Once_When_The_Template_Has_It(bool includeStackTrace)
	{
		var record = Write(Result.Fail("x", Error), o => { o.Template = LogTemplate.Detailed; o.IncludeStackTrace = includeStackTrace; });

		Assert.Equal(2, record.Text.Split("db").Length);
		Assert.Null(record.Exception);
	}

	[Fact]
	public void Exception_Is_Left_Out_When_Disabled()
	{
		var record = Write(Result.Fail("x", Error), o => { o.Template = LogTemplate.Detailed; o.IncludeException = false; o.IncludeStackTrace = true; });

		Assert.DoesNotContain("db", record.Text);
		Assert.Null(record.Exception);
	}

	// ---- Data ----

	private sealed class Dto
	{
		public string Name { get; set; } = "a";
		public bool Throws { get; init; }
		public override string ToString() => Throws ? throw new InvalidOperationException() : $"Dto({Name})";
	}

	[Fact]
	public void Data_Is_Written_Only_When_Enabled()
	{
		Assert.Equal("Dto(a)", Write(Result.Ok(new Dto()), o => { o.Template = "{Data}"; o.IncludeData = true; }).Text);
		Assert.Equal("null", Write(Result.Fail<Dto>("x"), o => { o.Template = "{Data}"; o.IncludeData = true; }).Text);
		Assert.Equal("", Write(Result.Ok(new Dto()), o => o.Template = "{Data}").Text);
		Assert.Equal("", Write(Result.Ok("m"), o => { o.Template = "{Data}"; o.IncludeData = true; }).Text);
	}

	[Fact]
	public void Faulty_ToString_Does_Not_Break_Logging()
	{
		Assert.Equal("Dto", Write(Result.Ok(new Dto { Throws = true }), o => { o.Template = "{Data}"; o.IncludeData = true; }).Text);
	}

	// ---- Yapısal log ----

	[Fact]
	public void Structured_State_Has_A_Constant_Template_And_Queryable_Fields()
	{
		var first = Write(Result.Fail(6001, "bir").WithTraceId("t-1"));
		var second = Write(Result.Critical("iki"));

		Assert.Equal("{ReturnMessage:l}", first.State["{OriginalFormat}"]);
		Assert.Equal(first.State["{OriginalFormat}"], second.State["{OriginalFormat}"]);
		Assert.Equal(first.Text, first.State["ReturnMessage"]);
		Assert.Equal((Severity.Error, false, 6001, "t-1", "ErrorReturn"),
			(first.State["ReturnSeverity"], first.State["ReturnStatus"], first.State["ReturnErrorCode"], first.State["ReturnTraceId"], first.State["ReturnType"]));
	}

	[Fact]
	public void Disabled_Level_Is_Not_Logged()
	{
		var target = new CapturingLogger { Enabled = false };

		new ReturnLogger(target, new ReturnLoggingOptions { EnableAsyncLogging = false }).Log(Result.Fail("x"));

		Assert.Empty(target.Records);
	}

	// ---- Async kip ----

	[Fact]
	public void Async_Queue_Is_Drained_On_Dispose()
	{
		var target = new CapturingLogger();
		var logger = new ReturnLogger(target, new ReturnLoggingOptions());

		for (var i = 0; i < 100; i++)
			logger.Log(Result.Fail($"{i}"));
		logger.Dispose();

		Assert.Equal(100, target.Records.Count);
	}

	[Fact]
	public void Async_Loop_Survives_A_Failing_Provider()
	{
		var target = new CapturingLogger();
		var calls = 0;
		target.BeforeLog = () => { if (++calls == 1) throw new InvalidOperationException("sağlayıcı"); };
		var logger = new ReturnLogger(target, new ReturnLoggingOptions { Template = "{Message}" });

		logger.Log(Result.Fail("bir"));
		logger.Log(Result.Fail("iki"));
		logger.Dispose();

		Assert.Contains("iki", target.Single.Text);
	}

	[Fact]
	public void Async_Entry_Keeps_The_Time_TraceId_And_Data_Of_The_Call()
	{
		using var gate = new ManualResetEventSlim();
		var target = new CapturingLogger { BeforeLog = gate.Wait };
		var logger = new ReturnLogger(target, new ReturnLoggingOptions { Template = "{Timestamp:O}|{TraceId}|{Data}", IncludeData = true });
		var dto = new Dto();

		logger.Log(Result.Fail("bekletir"));
		using var activity = new Activity("istek").SetIdFormat(ActivityIdFormat.W3C).Start();
		logger.Log(Result.Ok(dto));
		activity.Stop();
		var after = DateTime.Now;

		dto.Name = "değişti";
		Thread.Sleep(50);
		gate.Set();
		logger.Dispose();

		var record = target.Records[1];
		var parts = record.Text.Split('|');
		Assert.True(DateTime.Parse(parts[0], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind) <= after);
		Assert.Equal(activity.TraceId.ToHexString(), parts[1]);
		Assert.Equal("Dto(a)", parts[2]);
		Assert.Equal((activity.TraceId.ToHexString(), activity.SpanId.ToHexString()), (record.Scope["TraceId"], record.Scope["SpanId"]));
	}
}
