using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Return.Abstract;
using Return.Extensions;
using Return.Factory;
using Xunit;

namespace Return.Tests;

public class ReturnPipelineTests
{
	// ============================================================
	// MAP
	// ============================================================

	[Fact]
	public void Map_Transforms_Data_When_Success()
	{
		var result = Result.Ok(42).Map<int, string>(x => x.ToString());
		Assert.True(result.Status);
		Assert.Equal("42", result.Data);
	}

	[Fact]
	public void Map_Passes_Through_When_Error()
	{
		var result = Result.Fail<int>("error").Map<int, string>(x => x.ToString());
		Assert.False(result.Status);
		Assert.Equal("error", result.Message);
	}

	[Fact]
	public void Map_To_Different_Type()
	{
		var result = Result.Ok<string>("hello").Map<string, int>(s => s!.Length);
		Assert.True(result.Status);
		Assert.Equal(5, result.Data);
	}

	[Fact]
	public void Map_Null_Data()
	{
		var result = Result.Ok<string>(null).Map<string, int>(s => s?.Length ?? 0);
		Assert.True(result.Status);
		Assert.Equal(0, result.Data);
	}

	// ============================================================
	// BIND
	// ============================================================

	[Fact]
	public void Bind_Returns_Bound_Result_When_Success()
	{
		var result = Result.Ok(42).Bind<int, string>(x => Result.Ok<string>(x.ToString()));
		Assert.True(result.Status);
		Assert.Equal("42", result.Data);
	}

	[Fact]
	public void Bind_Returns_Error_When_Bind_Fails()
	{
		var result = Result.Ok(42).Bind<int, string>(x => Result.Fail<string>("bind error"));
		Assert.False(result.Status);
		Assert.Equal("bind error", result.Message);
	}

	[Fact]
	public void Bind_Passes_Through_When_Error()
	{
		var result = Result.Fail<int>("original").Bind<int, string>(x => Result.Ok<string>(x.ToString()));
		Assert.False(result.Status);
		Assert.Equal("original", result.Message);
	}

	[Fact]
	public void Bind_Chain_Works()
	{
		IReturn<int> step1 = Result.Ok<string>("42")
			.Bind<string, int>(s => int.TryParse(s, out var n) ? Result.Ok(n) : Result.Fail<int>("parse error"));
		var step2 = step1.Bind<int, int>(n => Result.Ok(n * 2));

		Assert.True(step2.Status);
		Assert.Equal(84, step2.Data);
	}

	[Fact]
	public void Bind_Chain_Stops_On_Error()
	{
		IReturn<int> step1 = Result.Ok<string>("abc")
			.Bind<string, int>(s => int.TryParse(s, out var n) ? Result.Ok(n) : Result.Fail<int>("parse error"));
		var step2 = step1.Bind<int, int>(n => Result.Ok(n * 2));

		Assert.False(step2.Status);
		Assert.Equal("parse error", step2.Message);
	}

	// ============================================================
	// TAP
	// ============================================================

	[Fact]
	public void Tap_Executes_Action_And_Returns_Original()
	{
		var tapped = false;
		var result = Result.Ok(42).Tap(data => tapped = true);
		Assert.True(tapped);
		Assert.True(result.Status);
		Assert.Equal(42, result.Data);
	}

	[Fact]
	public void Tap_On_NonGeneric_Executes_Action()
	{
		var status = false;
		var result = Result.Ok<string>("success").Tap(r => status = r.Status);
		Assert.True(status);
	}

	[Fact]
	public void Tap_On_Error_Does_Not_Execute()
	{
		var tapped = false;
		var result = Result.Fail<int>("error").Tap(data => tapped = true);
		Assert.False(tapped);
		Assert.False(result.Status);
	}

	// ============================================================
	// ENSURE
	// ============================================================

	[Fact]
	public void Ensure_Passes_When_Condition_Met()
	{
		var result = Result.Ok(42).Ensure(x => x > 0, "Must be positive");
		Assert.True(result.Status);
		Assert.Equal(42, result.Data);
	}

	[Fact]
	public void Ensure_Fails_When_Condition_Not_Met()
	{
		var result = Result.Ok(-5).Ensure(x => x > 0, "Must be positive");
		Assert.False(result.Status);
		Assert.Equal("Must be positive", result.Message);
	}

	[Fact]
	public void Ensure_Passes_Through_Error()
	{
		var result = Result.Fail<int>("original").Ensure(x => x > 0, "Must be positive");
		Assert.False(result.Status);
		Assert.Equal("original", result.Message);
	}

	[Fact]
	public void Ensure_With_ErrorCode()
	{
		var result = Result.Ok(-5).Ensure(x => x > 0, 4001, "Must be positive");
		Assert.False(result.Status);
		Assert.Equal(4001, result.ErrorCode);
		Assert.Equal("Must be positive", result.Message);
	}

	[Fact]
	public void Ensure_Default_Message()
	{
		var result = Result.Ok(-5).Ensure(x => x > 0);
		Assert.False(result.Status);
		Assert.Equal("Condition not met", result.Message);
	}

	[Fact]
	public void Ensure_Chain()
	{
		IReturn<int> result = Result.Ok(25);
		result = result.Ensure(x => x > 0, "Must be positive");
		result = result.Ensure(x => x < 100, "Must be under 100");
		result = result.Ensure(x => x % 5 == 0, "Must be divisible by 5");

		Assert.True(result.Status);
		Assert.Equal(25, result.Data);
	}

	[Fact]
	public void Ensure_Chain_Fails()
	{
		IReturn<int> result = Result.Ok(150);
		result = result.Ensure(x => x > 0, "Must be positive");
		result = result.Ensure(x => x < 100, "Must be under 100");

		Assert.False(result.Status);
		Assert.Equal("Must be under 100", result.Message);
	}

	// ============================================================
	// ON WARNING / ON CRITICAL (sync)
	// ============================================================

	[Fact]
	public void OnWarning_Executes_On_Warning()
	{
		var called = false;
		var result = Result.Warn("warning").OnWarning(r => called = true);
		Assert.True(called);
		Assert.True(result.Status);
	}

	[Fact]
	public void OnWarning_Does_Not_Execute_On_Success()
	{
		var called = false;
		var result = Result.Ok("ok").OnWarning(r => called = true);
		Assert.False(called);
	}

	[Fact]
	public void OnWarning_Does_Not_Execute_On_Error()
	{
		var called = false;
		var result = Result.Fail("error").OnWarning(r => called = true);
		Assert.False(called);
	}

	[Fact]
	public void OnCritical_Executes_On_Critical()
	{
		var called = false;
		var result = Result.Critical("critical").OnCritical(r => called = true);
		Assert.True(called);
		Assert.False(result.Status);
	}

	[Fact]
	public void OnCritical_Does_Not_Execute_On_Error()
	{
		var called = false;
		var result = Result.Fail("error").OnCritical(r => called = true);
		Assert.False(called);
	}

	[Fact]
	public void OnWarning_Generic_Executes()
	{
		var called = false;
		var result = Result.Warn<int>("warning").OnWarning<int>(r => called = true);
		Assert.True(called);
	}

	[Fact]
	public void OnCritical_Generic_Executes()
	{
		var called = false;
		var result = Result.Critical<int>("critical").OnCritical<int>(r => called = true);
		Assert.True(called);
	}

	// ============================================================
	// SWITCH (sync)
	// ============================================================

	[Fact]
	public void Switch_On_Success()
	{
		var result = Result.Ok("ok");
		var value = result.Switch(
			onSuccess: r => "success",
			onWarning: r => "warning",
			onError: r => "error",
			onCritical: r => "critical");
		Assert.Equal("success", value);
	}

	[Fact]
	public void Switch_On_Warning()
	{
		var result = Result.Warn("warn");
		var value = result.Switch(
			onSuccess: r => "success",
			onWarning: r => "warning",
			onError: r => "error",
			onCritical: r => "critical");
		Assert.Equal("warning", value);
	}

	[Fact]
	public void Switch_On_Error()
	{
		var result = Result.Fail("fail");
		var value = result.Switch(
			onSuccess: r => "success",
			onWarning: r => "warning",
			onError: r => "error",
			onCritical: r => "critical");
		Assert.Equal("error", value);
	}

	[Fact]
	public void Switch_On_Critical()
	{
		var result = Result.Critical("crit");
		var value = result.Switch(
			onSuccess: r => "success",
			onWarning: r => "warning",
			onError: r => "error",
			onCritical: r => "critical");
		Assert.Equal("critical", value);
	}

	[Fact]
	public void Switch_Generic_On_Success_Gets_Data()
	{
		IReturn<int> result = Result.Ok(42);
		var value = result.Switch(
			onSuccess: data => data.ToString(),
			onWarning: r => "w",
			onError: r => "e",
			onCritical: r => "c");
		Assert.Equal("42", value);
	}

	// ============================================================
	// FULL PIPELINE CHAIN
	// ============================================================

	[Fact]
	public void Full_Pipeline_Chain()
	{
		var log = new List<string>();

		IReturn<int> step1 = Result.Ok<string>("42").Map<string, int>(s => int.Parse(s!));
		var step2 = step1.Ensure(n => n > 0, "Must be positive");
		IReturn<int> step3 = step2.Bind<int, int>(n => Result.Ok(n * 2));
		var step4 = step3.Tap(n => log.Add($"Got {n}"));
		step4.OnSuccess(n => log.Add($"Success: {n}"));
		step4.OnError(r => log.Add($"Error: {r.Message}"));

		Assert.True(step4.Status);
		Assert.Equal(84, step4.Data);
		Assert.Equal(2, log.Count);
		Assert.Equal("Got 84", log[0]);
		Assert.Equal("Success: 84", log[1]);
	}

	[Fact]
	public void Full_Pipeline_Chain_With_Error()
	{
		var log = new List<string>();

		IReturn<int> step1 = Result.Ok<string>("-5").Map<string, int>(s => int.Parse(s!));
		var step2 = step1.Ensure(n => n > 0, "Must be positive");
		IReturn<int> step3 = step2.Bind<int, int>(n => Result.Ok(n * 2));
		step3.Tap(n => log.Add($"Got {n}"));
		step3.OnError(r => log.Add($"Error: {r.Message}"));

		Assert.False(step3.Status);
		Assert.Equal("Must be positive", step3.Message);
		Assert.Single(log);
		Assert.Equal("Error: Must be positive", log[0]);
	}
}
