using Return.Abstract;
using Return.Extensions;
using Return.Factory;
using Xunit;

namespace Return.Tests;

public class ReturnAsyncReceiverTests
{
	// ---- Task alıcılı OnSuccess/OnError: async lambda async void olmamalı ----

	[Fact]
	public async Task Async_Lambda_In_Task_OnSuccess_And_OnError_Is_Awaited()
	{
		var done = 0;

		await Task.FromResult(Result.Ok()).OnSuccess(async _ => { await Task.Delay(20); done++; });
		await Task.FromResult(Result.Ok(1)).OnSuccess(async _ => { await Task.Delay(20); done++; });
		await Task.FromResult(Result.Fail("x")).OnError(async _ => { await Task.Delay(20); done++; });
		await Task.FromResult(Result.Fail<int>("x")).OnError(async _ => { await Task.Delay(20); done++; });

		Assert.Equal(4, done);
	}

	[Fact]
	public async Task Exception_In_Async_Callback_Reaches_The_Caller()
	{
		await Assert.ThrowsAsync<InvalidOperationException>(() =>
			Task.FromResult(Result.Ok(1)).OnSuccess(async _ => { await Task.Yield(); throw new InvalidOperationException(); }));
	}

	// ---- IReturn alıcılı async uzantılar ----

	[Fact]
	public async Task Sync_Result_Can_Start_An_Async_Chain()
	{
		var log = new List<string>();

		var result = await Result.Ok(2)
			.OnSuccessAsync(async x => { await Task.Yield(); log.Add($"ok {x}"); })
			.OnErrorAsync(async _ => { await Task.Yield(); log.Add("hata"); });
		var mapped = await result.MapAsync(async x => { await Task.Yield(); return x * 10; });
		var bound = await mapped.BindAsync(async x => { await Task.Yield(); return Result.Ok<string>($"#{x}"); });
		var tapped = await bound.TapAsync(async x => { await Task.Yield(); log.Add($"tap {x}"); });

		Assert.Equal("#20", tapped.Data);
		Assert.Equal(new[] { "ok 2", "tap #20" }, log);
	}

	[Fact]
	public async Task Failed_Result_Skips_Data_Callbacks()
	{
		var calls = 0;
		var failed = Result.Fail<int>(ReturnErrorCode.NotFound);
		Func<int, Task> count = _ => { calls++; return Task.CompletedTask; };

		await failed.OnSuccessAsync(count);
		await failed.TapAsync(count);
		var mapped = await failed.MapAsync(x => { calls++; return Task.FromResult(x); });
		var bound = await failed.BindAsync(x => { calls++; return Task.FromResult(Result.Ok(x)); });

		Assert.Equal(0, calls);
		Assert.Equal((1001, 1001), (mapped.ErrorCode, bound.ErrorCode));

		await failed.OnErrorAsync(_ => { calls++; return Task.CompletedTask; });
		Assert.Equal(1, calls);
	}

	[Fact]
	public async Task Non_Generic_Receivers_Work()
	{
		var log = new List<string>();
		Func<IReturn, Task> add = r => { log.Add(r.Message!); return Task.CompletedTask; };

		await Result.Ok("a").OnSuccessAsync(add);
		await Result.Fail("b").OnErrorAsync(add);
		await Result.Fail("c").TapAsync(add);

		Assert.Equal(new[] { "a", "b", "c" }, log);
	}

	[Fact]
	public async Task EnsureAsync_On_Sync_Result()
	{
		Assert.True((await Result.Ok(5).EnsureAsync(x => Task.FromResult(x > 0))).Status);
		Assert.Equal("m", (await Result.Ok(-5).EnsureAsync(x => Task.FromResult(x > 0), "m")).Message);
		Assert.Equal(2003, (await Result.Ok(-5).EnsureAsync(x => Task.FromResult(x > 0), 2003)).ErrorCode);
	}

	// ---- Task listesi ----

	[Fact]
	public async Task Task_Lists_Can_Be_Used_As_Extension_Receivers()
	{
		var tasks = new[] { Task.FromResult(Result.Ok(1)), Task.FromResult(Result.Ok(2)) };

		Assert.True((await tasks.WhenAllReturn()).Status);
		Assert.Equal(1, (await tasks.WhenAnyReturn()).Data);
		Assert.Equal(new[] { 1, 2 }, (await tasks.CombineAllAsync()).Data);

		var plain = new List<Task<IReturn>> { Task.FromResult(Result.Fail("a")), Task.FromResult(Result.Fail("b")) };
		Assert.Equal("a | b", (await plain.WhenAllReturn()).Message);
		Assert.Equal("a", (await plain.WhenAnyReturn()).Message);
	}

	[Fact]
	public async Task WhenAnyReturn_Returns_The_First_Completed()
	{
		var never = new TaskCompletionSource<IReturn<int>>();

		var first = await new[] { never.Task, Task.FromResult(Result.Ok(7)) }.WhenAnyReturn();

		Assert.Equal(7, first.Data);
	}

	[Fact]
	public async Task IsSuccess_And_IsError_Work_On_Typed_Tasks()
	{
		Assert.True(await Task.FromResult(Result.Ok(1)).IsSuccessAsync());
		Assert.True(await Task.FromResult(Result.Fail<int>("x")).IsErrorAsync());
		Assert.True(await Task.FromResult(Result.Ok()).IsSuccessAsync());
	}
}
