using Xunit;
using Return.Abstract;
using Return.Concrete;
using Return.Context;
using Return.Extensions;
using Return.Factory;
using Return.Localization;
using Return.Structs;

namespace Return.Tests;

/// <summary>Zincirde ilerleyen sonucun hata kodu, önem seviyesi, mesaj ve bağlamı kaybetmediğini sınar.</summary>
public class ReturnPropagationTests
{
	private static readonly ReturnContext Ctx = new() { TraceId = "t" };

	private static IReturn<int> CriticalSource() =>
		new CriticalReturn<int>(ReturnErrorCode.DatabaseError, "db") { Context = Ctx };

	private static IReturn<int> WarningSource() =>
		new WarningReturn<int>(5, "eski") { ErrorCode = 6001, Context = Ctx };

	public static TheoryData<string, Func<IReturn<int>, Task<IReturn<string>>>> Steps => new()
	{
		{ "Map", r => Task.FromResult(r.Map(x => x.ToString())) },
		{ "Bind", r => Task.FromResult(r.Bind(x => Result.Ok<string>(x.ToString()))) },
		{ "MapAsync", r => Task.FromResult(r).MapAsync(x => x.ToString()) },
		{ "MapAsync/Task", r => Task.FromResult(r).MapAsync(async x => { await Task.Yield(); return (string?)x.ToString(); }) },
		{ "BindAsync", r => Task.FromResult(r).BindAsync(x => Result.Ok<string>(x.ToString())) },
		{ "BindAsync/Task", r => Task.FromResult(r).BindAsync(async x => { await Task.Yield(); return Result.Ok<string>(x.ToString()); }) }
	};

	[Theory]
	[MemberData(nameof(Steps))]
	public async Task Failure_Keeps_Code_Severity_And_Context(string name, Func<IReturn<int>, Task<IReturn<string>>> step)
	{
		var result = await step(CriticalSource());

		Assert.True(result.Severity == Severity.Critical, name);
		Assert.Equal(4001, result.ErrorCode);
		Assert.Equal("db", result.Message);
		Assert.Equal("t", result.GetTraceId());
	}

	[Theory]
	[MemberData(nameof(Steps))]
	public async Task Failure_Is_Reported_Once(string name, Func<IReturn<int>, Task<IReturn<string>>> step)
	{
		using var probe = new HookProbe();

		await step(Result.Fail<int>("tekil"));

		Assert.True(probe.Items.Count == 1, $"{name}: {probe.Items.Count}");
	}

	[Fact]
	public void Failure_From_Struct_Is_Reported_When_It_Becomes_A_Record()
	{
		// Struct sonuçlar hook'a hiç düşmez; kayda dönüştükleri ilk adımda bildirilmeleri gerekir.
		using var probe = new HookProbe();

		new ErrorReturnStruct<int>(Message: "struct").Map(x => x + 1).Map(x => x + 1);

		Assert.Equal("struct", Assert.Single(probe.Items).Message);
	}

	[Fact]
	public void Failure_From_Unreported_Custom_Record_Is_Reported()
	{
		using var probe = new HookProbe();

		new Return.Base.Return<int>(false, 0, "özel", null).Map(x => x + 1);

		Assert.Equal("özel", Assert.Single(probe.Items).Message);
	}

	[Fact]
	public async Task Map_Keeps_Warning_Message_Code_And_Context()
	{
		var results = new[]
		{
			WarningSource().Map(x => x + 1),
			await Task.FromResult(WarningSource()).MapAsync(x => x + 1),
			await Task.FromResult(WarningSource()).MapAsync(x => Task.FromResult(x + 1))
		};

		foreach (var result in results)
		{
			Assert.Equal((true, Severity.Warning, "eski", 6001, "t", 6),
				(result.Status, result.Severity, result.Message, result.ErrorCode, result.GetTraceId(), result.Data));
		}
	}

	[Fact]
	public void Map_Keeps_Success_Message_And_Exception()
	{
		var ex = new Exception("not");

		var result = new SuccessReturn<int>(5, "m", ex).Map(x => x + 1);

		Assert.Equal((Severity.Success, "m", 6), (result.Severity, result.Message, result.Data));
		Assert.Same(ex, result.Exception);
	}

	[Fact]
	public void Map_Does_Not_Report_The_Same_Warning_Again()
	{
		using var probe = new HookProbe();

		Result.Warn(5, "eski").Map(x => x + 1).Map(x => x + 1);

		Assert.Single(probe.Items);
	}

	// ---- Ensure ----

	[Fact]
	public async Task Ensure_With_Code_Uses_Localized_Message()
	{
		ReturnLocalization.Language = ReturnLanguage.Turkish;
		try
		{
			Assert.Equal("Değer geçerli aralıkta değil", Result.Ok(-5).Ensure(x => x > 0, 2003).Message);
			Assert.Equal("Değer geçerli aralıkta değil",
				(await Task.FromResult(Result.Ok(-5)).EnsureAsync(x => Task.FromResult(x > 0), 2003)).Message);
			Assert.Equal("Condition not met", Result.Ok(-5).Ensure(x => x > 0, 6999).Message);
			Assert.Equal("açık", Result.Ok(-5).Ensure(x => x > 0, 2003, "açık").Message);
		}
		finally
		{
			ReturnLocalization.Language = ReturnLanguage.Auto;
		}
	}

	[Fact]
	public async Task Ensure_Keeps_Context_And_Hook_Sees_It()
	{
		IReturn<int> source = new SuccessReturn<int>(-5) { Context = Ctx };
		using var probe = new HookProbe();

		var results = new[]
		{
			source.Ensure(x => x > 0),
			source.Ensure(x => x > 0, 2003),
			await Task.FromResult(source).EnsureAsync(x => Task.FromResult(x > 0)),
			await Task.FromResult(source).EnsureAsync(x => Task.FromResult(x > 0), 2003)
		};

		Assert.All(results, r => Assert.Equal((false, "t"), (r.Status, r.GetTraceId())));
		Assert.Equal(new int?[] { null, 2003, null, 2003 }, results.Select(r => r.ErrorCode));
		Assert.All(probe.Items, i => Assert.Equal("t", i.TraceId));
	}

	// ---- Combine ----

	[Fact]
	public async Task CombineAll_Keeps_First_ErrorCode()
	{
		var ok = Result.Ok(1);
		var notFound = Result.Fail<int>(ReturnErrorCode.NotFound);
		var conflict = Result.Fail<int>(ReturnErrorCode.Conflict);

		Assert.Equal(1001, Result.CombineAll(ok, notFound, conflict).ErrorCode);
		Assert.Equal(1001, (await ReturnAsyncExtensions.CombineAllAsync(Task.FromResult(ok), Task.FromResult(notFound))).ErrorCode);
	}

	[Fact]
	public void Combine_Keeps_Critical()
	{
		var combined = Result.Combine(Result.Critical("a"), Result.Fail("b"));
		var all = Result.CombineAll(Result.Fail<int>("a"), Result.Critical<int>("b"));

		Assert.Equal((Severity.Critical, "a | b"), (combined.Severity, combined.Message));
		Assert.Equal((Severity.Critical, "a | b"), (all.Severity, all.Message));
	}

	[Fact]
	public void Combine_Keeps_Warning_When_There_Is_No_Error()
	{
		var combined = Result.Combine(Result.Warn("stok az"), Result.Ok());
		var all = Result.CombineAll(Result.Warn(1, "w"), Result.Ok(2));

		Assert.Equal((true, Severity.Warning, "stok az"), (combined.Status, combined.Severity, combined.Message));
		Assert.Equal((true, Severity.Warning, "w"), (all.Status, all.Severity, all.Message));
		Assert.Equal(new[] { 1, 2 }, all.Data);
	}

	[Fact]
	public void Combine_Does_Not_Mix_Warnings_Into_Errors()
	{
		var combined = Result.Combine(Result.Fail("x"), Result.Warn("y"));

		Assert.Equal((Severity.Error, "x"), (combined.Severity, combined.Message));
	}
}
