using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Return.Abstract;
using Return.Extensions;
using Return.Factory;
using Xunit;

namespace Return.Tests;

public class ReturnAsyncPipelineTests
{
	// ============================================================
	// MAP ASYNC
	// ============================================================

	[Fact]
	public async Task MapAsync_Transforms_Data_When_Success()
	{
		var result = await Task.FromResult(Result.Ok(42)).MapAsync<int, string>(x => x.ToString());
		Assert.True(result.Status);
		Assert.Equal("42", result.Data);
	}

	[Fact]
	public async Task MapAsync_With_Async_Mapper()
	{
		var result = await Task.FromResult(Result.Ok(42))
			.MapAsync<int, string>(async x => await Task.FromResult(x.ToString()));
		Assert.True(result.Status);
		Assert.Equal("42", result.Data);
	}

	[Fact]
	public async Task MapAsync_Passes_Through_Error()
	{
		var result = await Task.FromResult(Result.Fail<int>("error"))
			.MapAsync<int, string>(x => x.ToString());
		Assert.False(result.Status);
		Assert.Equal("error", result.Message);
	}

	// ============================================================
	// BIND ASYNC
	// ============================================================

	[Fact]
	public async Task BindAsync_Returns_Bound_Result()
	{
		var result = await Task.FromResult(Result.Ok(42))
			.BindAsync<int, string>(x => Result.Ok<string>(x.ToString()));
		Assert.True(result.Status);
		Assert.Equal("42", result.Data);
	}

	[Fact]
	public async Task BindAsync_With_Async_Bind()
	{
		var result = await Task.FromResult(Result.Ok(42))
			.BindAsync<int, string>(async x => await Task.FromResult(Result.Ok<string>(x.ToString())));
		Assert.True(result.Status);
		Assert.Equal("42", result.Data);
	}

	[Fact]
	public async Task BindAsync_Returns_Error_When_Bind_Fails()
	{
		var result = await Task.FromResult(Result.Ok(42))
			.BindAsync<int, string>(x => Result.Fail<string>("bind fail"));
		Assert.False(result.Status);
		Assert.Equal("bind fail", result.Message);
	}

	[Fact]
	public async Task BindAsync_Passes_Through_Error()
	{
		var result = await Task.FromResult(Result.Fail<int>("original"))
			.BindAsync<int, string>(x => Result.Ok<string>(x.ToString()));
		Assert.False(result.Status);
		Assert.Equal("original", result.Message);
	}

	[Fact]
	public async Task BindAsync_Chain()
	{
		IReturn<int> step1 = await Task.FromResult(Result.Ok<string>("42"))
			.BindAsync<string, int>(s => int.TryParse(s, out var n) ? Result.Ok(n) : Result.Fail<int>("parse"));
		var step2 = await Task.FromResult(step1)
			.BindAsync<int, int>(n => Result.Ok(n * 2));

		Assert.True(step2.Status);
		Assert.Equal(84, step2.Data);
	}

	// ============================================================
	// TAP ASYNC
	// ============================================================

	[Fact]
	public async Task TapAsync_Executes_And_Returns_Original()
	{
		var tapped = false;
		var result = await Task.FromResult(Result.Ok(42))
			.TapAsync(data => { tapped = true; });
		Assert.True(tapped);
		Assert.Equal(42, result.Data);
	}

	[Fact]
	public async Task TapAsync_With_Async_Action()
	{
		var tapped = false;
		var result = await Task.FromResult(Result.Ok(42))
			.TapAsync(async data => { tapped = true; await Task.Yield(); });
		Assert.True(tapped);
	}

	[Fact]
	public async Task TapAsync_On_NonGeneric()
	{
		var called = false;
		var result = await Task.FromResult<IReturn>(Result.Ok("ok"))
			.TapAsync(r => { called = true; });
		Assert.True(called);
	}

	[Fact]
	public async Task TapAsync_On_Error_Does_Not_Execute()
	{
		var tapped = false;
		var result = await Task.FromResult(Result.Fail<int>("error"))
			.TapAsync(data => { tapped = true; });
		Assert.False(tapped);
	}

	// ============================================================
	// ENSURE ASYNC
	// ============================================================

	[Fact]
	public async Task EnsureAsync_Passes_When_Condition_Met()
	{
		var result = await Task.FromResult(Result.Ok(42))
			.EnsureAsync(async x => await Task.FromResult(x > 0), "Must be positive");
		Assert.True(result.Status);
		Assert.Equal(42, result.Data);
	}

	[Fact]
	public async Task EnsureAsync_Fails_When_Condition_Not_Met()
	{
		var result = await Task.FromResult(Result.Ok(-5))
			.EnsureAsync(async x => await Task.FromResult(x > 0), "Must be positive");
		Assert.False(result.Status);
		Assert.Equal("Must be positive", result.Message);
	}

	[Fact]
	public async Task EnsureAsync_Passes_Through_Error()
	{
		var result = await Task.FromResult(Result.Fail<int>("original"))
			.EnsureAsync(async x => await Task.FromResult(x > 0), "Must be positive");
		Assert.False(result.Status);
		Assert.Equal("original", result.Message);
	}

	[Fact]
	public async Task EnsureAsync_With_ErrorCode()
	{
		var result = await Task.FromResult(Result.Ok(-5))
			.EnsureAsync(async x => await Task.FromResult(x > 0), 4001, "Must be positive");
		Assert.False(result.Status);
		Assert.Equal(4001, result.ErrorCode);
	}

	// ============================================================
	// ON WARNING / ON CRITICAL ASYNC
	// ============================================================

	[Fact]
	public async Task OnWarningAsync_Executes_On_Warning()
	{
		var called = false;
		await Task.FromResult<IReturn>(Result.Warn("warning"))
			.OnWarningAsync(async r => { called = true; await Task.Yield(); });
		Assert.True(called);
	}

	[Fact]
	public async Task OnWarningAsync_Does_Not_Execute_On_Success()
	{
		var called = false;
		await Task.FromResult<IReturn>(Result.Ok("ok"))
			.OnWarningAsync(async r => { called = true; await Task.Yield(); });
		Assert.False(called);
	}

	[Fact]
	public async Task OnCriticalAsync_Executes_On_Critical()
	{
		var called = false;
		await Task.FromResult<IReturn>(Result.Critical("critical"))
			.OnCriticalAsync(async r => { called = true; await Task.Yield(); });
		Assert.True(called);
	}

	[Fact]
	public async Task OnCriticalAsync_Does_Not_Execute_On_Error()
	{
		var called = false;
		await Task.FromResult<IReturn>(Result.Fail("error"))
			.OnCriticalAsync(async r => { called = true; await Task.Yield(); });
		Assert.False(called);
	}

	[Fact]
	public async Task OnWarningAsync_Generic_Executes()
	{
		var called = false;
		await Task.FromResult(Result.Warn<int>("warning"))
			.OnWarningAsync<int>(async r => { called = true; await Task.Yield(); });
		Assert.True(called);
	}

	[Fact]
	public async Task OnCriticalAsync_Generic_Executes()
	{
		var called = false;
		await Task.FromResult(Result.Critical<int>("critical"))
			.OnCriticalAsync<int>(async r => { called = true; await Task.Yield(); });
		Assert.True(called);
	}

	// ============================================================
	// SWITCH ASYNC
	// ============================================================

	[Fact]
	public async Task SwitchAsync_On_Success()
	{
		var value = await Task.FromResult<IReturn>(Result.Ok("ok"))
			.SwitchAsync(
				onSuccess: async r => await Task.FromResult("success"),
				onWarning: async r => await Task.FromResult("warning"),
				onError: async r => await Task.FromResult("error"),
				onCritical: async r => await Task.FromResult("critical"));
		Assert.Equal("success", value);
	}

	[Fact]
	public async Task SwitchAsync_On_Warning()
	{
		var value = await Task.FromResult<IReturn>(Result.Warn("warn"))
			.SwitchAsync(
				onSuccess: async r => await Task.FromResult("success"),
				onWarning: async r => await Task.FromResult("warning"),
				onError: async r => await Task.FromResult("error"),
				onCritical: async r => await Task.FromResult("critical"));
		Assert.Equal("warning", value);
	}

	[Fact]
	public async Task SwitchAsync_On_Error()
	{
		var value = await Task.FromResult<IReturn>(Result.Fail("fail"))
			.SwitchAsync(
				onSuccess: async r => await Task.FromResult("success"),
				onWarning: async r => await Task.FromResult("warning"),
				onError: async r => await Task.FromResult("error"),
				onCritical: async r => await Task.FromResult("critical"));
		Assert.Equal("error", value);
	}

	[Fact]
	public async Task SwitchAsync_On_Critical()
	{
		var value = await Task.FromResult<IReturn>(Result.Critical("crit"))
			.SwitchAsync(
				onSuccess: async r => await Task.FromResult("success"),
				onWarning: async r => await Task.FromResult("warning"),
				onError: async r => await Task.FromResult("error"),
				onCritical: async r => await Task.FromResult("critical"));
		Assert.Equal("critical", value);
	}

	[Fact]
	public async Task SwitchAsync_Generic_On_Success_Gets_Data()
	{
		var value = await Task.FromResult(Result.Ok(42))
			.SwitchAsync(
				onSuccess: async data => await Task.FromResult(data.ToString()),
				onWarning: async r => await Task.FromResult("w"),
				onError: async r => await Task.FromResult("e"),
				onCritical: async r => await Task.FromResult("c"));
		Assert.Equal("42", value);
	}

	// ============================================================
	// WHEN ALL RETURN
	// ============================================================

	[Fact]
	public async Task WhenAllReturn_All_Success()
	{
		var t1 = Task.FromResult<IReturn>(Result.Ok("a"));
		var t2 = Task.FromResult<IReturn>(Result.Ok("b"));
		var t3 = Task.FromResult<IReturn>(Result.Ok("c"));

		var result = await ReturnAsyncExtensions.WhenAllReturn(t1, t2, t3);
		Assert.True(result.Status);
	}

	[Fact]
	public async Task WhenAllReturn_One_Fail()
	{
		var t1 = Task.FromResult<IReturn>(Result.Ok("a"));
		var t2 = Task.FromResult<IReturn>(Result.Fail("error"));
		var t3 = Task.FromResult<IReturn>(Result.Ok("c"));

		var result = await ReturnAsyncExtensions.WhenAllReturn(t1, t2, t3);
		Assert.False(result.Status);
	}

	[Fact]
	public async Task WhenAllReturn_With_Enumerable()
	{
		var tasks = Enumerable.Range(0, 5)
			.Select(i => Task.FromResult<IReturn>(Result.Ok(i.ToString())));

		var result = await ReturnAsyncExtensions.WhenAllReturn(tasks);
		Assert.True(result.Status);
	}

	// ============================================================
	// WHEN ANY RETURN
	// ============================================================

	[Fact]
	public async Task WhenAnyReturn_Returns_First_Completed()
	{
		var t1 = Task.FromResult<IReturn>(Result.Ok("fast"));
		var t2 = Task.Delay(100).ContinueWith(_ => Result.Fail("slow") as IReturn);

		var result = await ReturnAsyncExtensions.WhenAnyReturn(t1, t2);
		Assert.True(result.Status);
	}

	// ============================================================
	// COMBINE ALL ASYNC
	// ============================================================

	[Fact]
	public async Task CombineAllAsync_All_Success()
	{
		var t1 = Task.FromResult(Result.Ok(1));
		var t2 = Task.FromResult(Result.Ok(2));
		var t3 = Task.FromResult(Result.Ok(3));

		var result = await ReturnAsyncExtensions.CombineAllAsync(t1, t2, t3);
		Assert.True(result.Status);
		Assert.Equal(3, result.Data!.Count);
		Assert.Contains(1, result.Data);
		Assert.Contains(2, result.Data);
		Assert.Contains(3, result.Data);
	}

	[Fact]
	public async Task CombineAllAsync_One_Fail()
	{
		var t1 = Task.FromResult(Result.Ok(1));
		var t2 = Task.FromResult(Result.Fail<int>("error"));

		var result = await ReturnAsyncExtensions.CombineAllAsync(t1, t2);
		Assert.False(result.Status);
	}

	[Fact]
	public async Task CombineAllAsync_With_Enumerable()
	{
		var tasks = Enumerable.Range(0, 5)
			.Select(i => Task.FromResult(Result.Ok(i)));

		var result = await ReturnAsyncExtensions.CombineAllAsync(tasks);
		Assert.True(result.Status);
		Assert.Equal(5, result.Data!.Count);
	}

	// ============================================================
	// FULL ASYNC PIPELINE CHAIN
	// ============================================================

	[Fact]
	public async Task Full_Async_Pipeline_Chain()
	{
		var log = new List<string>();

		IReturn<int> step1 = await Task.FromResult(Result.Ok<string>("42"))
			.MapAsync<string, int>(s => int.Parse(s!));
		var step2 = await Task.FromResult(step1)
			.EnsureAsync(async n => await Task.FromResult(n > 0), "Must be positive");
		IReturn<int> step3 = await Task.FromResult(step2)
			.BindAsync<int, int>(async n => await Task.FromResult(Result.Ok(n * 2)));
		var step4 = await Task.FromResult(step3)
			.TapAsync(async n => { log.Add($"Got {n}"); await Task.Yield(); });
		await Task.FromResult(step4)
			.OnSuccessAsync(async n => { log.Add($"Success: {n}"); await Task.Yield(); });

		Assert.True(step4.Status);
		Assert.Equal(84, step4.Data);
		Assert.Equal(2, log.Count);
	}

	[Fact]
	public async Task Full_Async_Pipeline_With_Severity()
	{
		var log = new List<string>();

		var result = await Task.FromResult<IReturn>(Result.Warn("warning"))
			.OnWarningAsync(async r => { log.Add("warned"); await Task.Yield(); })
			.OnErrorAsync(async r => { log.Add("error"); await Task.Yield(); })
			.OnCriticalAsync(async r => { log.Add("critical"); await Task.Yield(); });

		Assert.True(result.Status);
		Assert.Single(log);
		Assert.Equal("warned", log[0]);
	}

	[Fact]
	public async Task Full_Async_Pipeline_With_Switch()
	{
		var result = await Task.FromResult<IReturn>(Result.Critical("crit"))
			.SwitchAsync(
				onSuccess: async r => await Task.FromResult("ok"),
				onWarning: async r => await Task.FromResult("warn"),
				onError: async r => await Task.FromResult("err"),
				onCritical: async r => await Task.FromResult(r.Message!));

		Assert.Equal("crit", result);
	}
}
