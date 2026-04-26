using System;
using System.Threading.Tasks;
using Xunit;
using Return.Abstract;
using Return.Concrete;
using Return.Extensions;
using Return.Factory;

namespace Return.Tests;

public class ReturnAsyncTests
{
	// ============================================================
	// MATCH ASYNC — IReturn
	// ============================================================

	[Fact]
	public async Task MatchAsync_OnSuccess_CallsSuccessFunc()
	{
		var task = Task.FromResult<IReturn>(new SuccessReturn("ok"));
		var result = await task.MatchAsync(
			r => Task.FromResult($"success: {r.Message}"),
			r => Task.FromResult($"error: {r.Message}")
		);
		Assert.Equal("success: ok", result);
	}

	[Fact]
	public async Task MatchAsync_OnError_CallsErrorFunc()
	{
		var task = Task.FromResult<IReturn>(new ErrorReturn("fail"));
		var result = await task.MatchAsync(
			r => Task.FromResult("ok"),
			r => Task.FromResult($"error: {r.Message}")
		);
		Assert.Equal("error: fail", result);
	}

	// ============================================================
	// MATCH ASYNC — IReturn<T>
	// ============================================================

	[Fact]
	public async Task MatchAsync_Typed_OnSuccess_CallsSuccessFunc()
	{
		var task = Task.FromResult<IReturn<int>>(new SuccessReturn<int>(42));
		var result = await task.MatchAsync(
			data => Task.FromResult($"data: {data}"),
			r => Task.FromResult("error")
		);
		Assert.Equal("data: 42", result);
	}

	[Fact]
	public async Task MatchAsync_Typed_OnError_CallsErrorFunc()
	{
		var task = Task.FromResult<IReturn<string>>(new ErrorReturn<string>(default(string), "fail", null));
		var result = await task.MatchAsync(
			data => Task.FromResult($"data: {data}"),
			r => Task.FromResult($"error: {r.Message}")
		);
		Assert.Equal("error: fail", result);
	}

	// ============================================================
	// ON SUCCESS ASYNC
	// ============================================================

	[Fact]
	public async Task OnSuccessAsync_Called_OnSuccess()
	{
		var task = Task.FromResult<IReturn>(new SuccessReturn());
		string? captured = null;
		await task.OnSuccessAsync(r => { captured = "called"; return Task.CompletedTask; });
		Assert.Equal("called", captured);
	}

	[Fact]
	public async Task OnSuccessAsync_NotCalled_OnError()
	{
		var task = Task.FromResult<IReturn>(new ErrorReturn());
		string? captured = null;
		await task.OnSuccessAsync(r => { captured = "called"; return Task.CompletedTask; });
		Assert.Null(captured);
	}

	[Fact]
	public async Task OnSuccessAsync_T_Called_OnSuccess()
	{
		var task = Task.FromResult<IReturn<string>>(new SuccessReturn<string>("hello"));
		string? captured = null;
		await task.OnSuccessAsync(data => { captured = data; return Task.CompletedTask; });
		Assert.Equal("hello", captured);
	}

	[Fact]
	public async Task OnSuccessAsync_T_NotCalled_OnError()
	{
		var task = Task.FromResult<IReturn<int>>(new ErrorReturn<int>(default(int), "err", null));
		int? captured = null;
		await task.OnSuccessAsync(data => { captured = data; return Task.CompletedTask; });
		Assert.Null(captured);
	}

	// ============================================================
	// ON ERROR ASYNC
	// ============================================================

	[Fact]
	public async Task OnErrorAsync_Called_OnError()
	{
		var task = Task.FromResult<IReturn>(new ErrorReturn("msg"));
		string? captured = null;
		await task.OnErrorAsync(r => { captured = r.Message; return Task.CompletedTask; });
		Assert.Equal("msg", captured);
	}

	[Fact]
	public async Task OnErrorAsync_NotCalled_OnSuccess()
	{
		var task = Task.FromResult<IReturn>(new SuccessReturn());
		string? captured = null;
		await task.OnErrorAsync(r => { captured = "called"; return Task.CompletedTask; });
		Assert.Null(captured);
	}

	[Fact]
	public async Task OnErrorAsync_T_Called_OnError()
	{
		var task = Task.FromResult<IReturn<string>>(new ErrorReturn<string>(default(string), "err", null));
		string? captured = null;
		await task.OnErrorAsync(r => { captured = r.Message; return Task.CompletedTask; });
		Assert.Equal("err", captured);
	}

	[Fact]
	public async Task OnErrorAsync_T_NotCalled_OnSuccess()
	{
		var task = Task.FromResult<IReturn<int>>(new SuccessReturn<int>(42));
		string? captured = null;
		await task.OnErrorAsync(r => { captured = "called"; return Task.CompletedTask; });
		Assert.Null(captured);
	}

	// ============================================================
	// SYNC CALLBACKS ON TASK
	// ============================================================

	[Fact]
	public async Task OnSuccess_Task_SyncCallback_Called()
	{
		var task = Task.FromResult<IReturn>(new SuccessReturn("ok"));
		string? captured = null;
		var result = await task.OnSuccess(r => captured = r.Message);
		Assert.Equal("ok", captured);
		Assert.True(result.Status);
	}

	[Fact]
	public async Task OnError_Task_SyncCallback_Called()
	{
		var task = Task.FromResult<IReturn>(new ErrorReturn("fail"));
		string? captured = null;
		var result = await task.OnError(r => captured = r.Message);
		Assert.Equal("fail", captured);
		Assert.False(result.Status);
	}

	[Fact]
	public async Task OnSuccess_Task_T_SyncCallback_Called()
	{
		var task = Task.FromResult<IReturn<int>>(new SuccessReturn<int>(99));
		int? captured = null;
		var result = await task.OnSuccess(data => captured = data);
		Assert.Equal(99, captured);
		Assert.True(result.Status);
	}

	[Fact]
	public async Task OnError_Task_T_SyncCallback_Called()
	{
		var task = Task.FromResult<IReturn<string>>(new ErrorReturn<string>(default(string), "x", null));
		string? captured = null;
		var result = await task.OnError(r => captured = r.Message);
		Assert.Equal("x", captured);
	}

	// ============================================================
	// CHAINING ASYNC
	// ============================================================

	[Fact]
	public async Task Chaining_OnSuccessAsync_OnErrorAsync()
	{
		bool successCalled = false;
		bool errorCalled = false;
		var task = Task.FromResult<IReturn>(new SuccessReturn());
		await task.OnSuccessAsync(r => { successCalled = true; return Task.CompletedTask; })
				 .OnErrorAsync(r => { errorCalled = true; return Task.CompletedTask; });
		Assert.True(successCalled);
		Assert.False(errorCalled);
	}

	[Fact]
	public async Task Chaining_OnErrorAsync_OnSuccessAsync()
	{
		bool successCalled = false;
		bool errorCalled = false;
		var task = Task.FromResult<IReturn>(new ErrorReturn());
		await task.OnErrorAsync(r => { errorCalled = true; return Task.CompletedTask; })
				 .OnSuccessAsync(r => { successCalled = true; return Task.CompletedTask; });
		Assert.True(errorCalled);
		Assert.False(successCalled);
	}

	[Fact]
	public async Task Chaining_SyncOnTask_Success()
	{
		bool successCalled = false;
		bool errorCalled = false;
		var task = Task.FromResult<IReturn>(new SuccessReturn());
		await task.OnSuccess(r => successCalled = true)
				 .OnError(r => errorCalled = true);
		Assert.True(successCalled);
		Assert.False(errorCalled);
	}

	// ============================================================
	// GET DATA OR DEFAULT ASYNC
	// ============================================================

	[Fact]
	public async Task GetDataOrDefaultAsync_ReturnsData_WhenNotNull()
	{
		var task = Task.FromResult<IReturn<string>>(new SuccessReturn<string>("hello"));
		var data = await task.GetDataOrDefaultAsync();
		Assert.Equal("hello", data);
	}

	[Fact]
	public async Task GetDataOrDefaultAsync_ReturnsDefault_WhenNull()
	{
		var task = Task.FromResult<IReturn<string>>(new SuccessReturn<string>());
		var data = await task.GetDataOrDefaultAsync("fallback");
		Assert.Equal("fallback", data);
	}

	// ============================================================
	// IS SUCCESS / IS ERROR ASYNC
	// ============================================================

	[Fact]
	public async Task IsSuccessAsync_ReturnsTrue_OnSuccess()
	{
		var task = Task.FromResult<IReturn>(new SuccessReturn());
		Assert.True(await task.IsSuccessAsync());
	}

	[Fact]
	public async Task IsSuccessAsync_ReturnsFalse_OnError()
	{
		var task = Task.FromResult<IReturn>(new ErrorReturn());
		Assert.False(await task.IsSuccessAsync());
	}

	[Fact]
	public async Task IsErrorAsync_ReturnsTrue_OnError()
	{
		var task = Task.FromResult<IReturn>(new ErrorReturn());
		Assert.True(await task.IsErrorAsync());
	}

	[Fact]
	public async Task IsErrorAsync_ReturnsFalse_OnSuccess()
	{
		var task = Task.FromResult<IReturn>(new SuccessReturn());
		Assert.False(await task.IsErrorAsync());
	}

	// ============================================================
	// WARNING & CRITICAL WITH ASYNC
	// ============================================================

	[Fact]
	public async Task MatchAsync_Warning_CallsSuccess()
	{
		var task = Task.FromResult<IReturn>(new WarningReturn(" dikkat"));
		var result = await task.MatchAsync(
			r => Task.FromResult($"warn: {r.Message}"),
			r => Task.FromResult("error")
		);
		Assert.Equal("warn:  dikkat", result);
	}

	[Fact]
	public async Task MatchAsync_Critical_CallsError()
	{
		var task = Task.FromResult<IReturn>(new CriticalReturn("crash"));
		var result = await task.MatchAsync(
			r => Task.FromResult("ok"),
			r => Task.FromResult($"critical: {r.Message}")
		);
		Assert.Equal("critical: crash", result);
	}

	[Fact]
	public async Task OnSuccessAsync_Warning_Called()
	{
		var task = Task.FromResult<IReturn>(new WarningReturn("uyarı"));
		string? captured = null;
		await task.OnSuccessAsync(r => { captured = r.Message; return Task.CompletedTask; });
		Assert.Equal("uyarı", captured);
	}

	[Fact]
	public async Task OnErrorAsync_Critical_Called()
	{
		var task = Task.FromResult<IReturn>(new CriticalReturn("sistem çöktü"));
		string? captured = null;
		await task.OnErrorAsync(r => { captured = r.Message; return Task.CompletedTask; });
		Assert.Equal("sistem çöktü", captured);
	}

	// ============================================================
	// FACTORY + ASYNC
	// ============================================================

	[Fact]
	public async Task Result_Ok_WithAsync()
	{
		var task = Task.FromResult(Result.Ok("data", "msg"));
		var result = await task;
		Assert.True(result.Status);
		Assert.Equal("data", result.Data);
		Assert.Equal("msg", result.Message);
	}

	[Fact]
	public async Task Result_Fail_WithAsync()
	{
		var task = Task.FromResult(Result.Fail("async err"));
		var result = await task;
		Assert.False(result.Status);
		Assert.Equal("async err", result.Message);
	}

	[Fact]
	public async Task Result_Warn_WithAsync()
	{
		var task = Task.FromResult(Result.Warn("async warn"));
		var result = await task;
		Assert.True(result.Status);
		Assert.Equal(Severity.Warning, result.Severity);
	}

	[Fact]
	public async Task Result_Critical_WithAsync()
	{
		var task = Task.FromResult(Result.Critical("async critical"));
		var result = await task;
		Assert.False(result.Status);
		Assert.Equal(Severity.Critical, result.Severity);
	}
}
