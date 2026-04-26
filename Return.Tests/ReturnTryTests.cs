#pragma warning disable CS1591
using System;
using System.Threading.Tasks;
using Return.Abstract;
using Return.Factory;
using Xunit;

namespace Return.Tests;

public class ReturnTryTests
{
	// ============================================================
	// TRY — SYNC NON-GENERIC
	// ============================================================

	[Fact]
	public void Try_Success_Returns_Result()
	{
		var result = Result.Try(() => Result.Ok("done"));
		Assert.True(result.Status);
		Assert.Equal("done", result.Message);
	}

	[Fact]
	public void Try_Exception_Returns_ErrorReturn()
	{
		var result = Result.Try(() => throw new InvalidOperationException("boom"));
		Assert.False(result.Status);
		Assert.Equal("boom", result.Message);
		Assert.NotNull(result.Exception);
	}

	[Fact]
	public void Try_With_Custom_Error_Handler()
	{
		var result = Result.Try(
			() => throw new Exception("fail"),
			ex => Result.Critical($"Critical: {ex.Message}"));

		Assert.False(result.Status);
		Assert.Equal(Severity.Critical, result.Severity);
		Assert.Contains("Critical: fail", result.Message);
	}

	// ============================================================
	// TRY — SYNC GENERIC
	// ============================================================

	[Fact]
	public void Try_Generic_Success_Returns_Data()
	{
		var result = Result.Try(() => Result.Ok(42));
		Assert.True(result.Status);
		Assert.Equal(42, result.Data);
	}

	[Fact]
	public void Try_Generic_Exception_Returns_Error()
	{
		IReturn<int> ThrowingFunc() => throw new Exception("no data");
		var result = Result.Try(ThrowingFunc);
		Assert.False(result.Status);
		Assert.Equal("no data", result.Message);
	}

	[Fact]
	public void Try_Generic_With_Custom_Handler()
	{
		IReturn<int> ThrowingFunc() => throw new Exception("db down");
		var result = Result.Try(
			ThrowingFunc,
			ex => Result.Fail<int>($"Fallback: {ex.Message}"));

		Assert.False(result.Status);
		Assert.Contains("Fallback: db down", result.Message);
	}

	// ============================================================
	// TRY ASYNC — NON-GENERIC
	// ============================================================

	[Fact]
	public async Task TryAsync_Success_Returns_Result()
	{
		var result = await Result.TryAsync(() => Task.FromResult(Result.Ok("async ok")));
		Assert.True(result.Status);
		Assert.Equal("async ok", result.Message);
	}

	[Fact]
	public async Task TryAsync_Exception_Returns_Error()
	{
		var result = await Result.TryAsync(() => throw new Exception("async fail"));
		Assert.False(result.Status);
		Assert.Equal("async fail", result.Message);
	}

	[Fact]
	public async Task TryAsync_With_Sync_Custom_Handler()
	{
		var result = await Result.TryAsync(
			() => throw new Exception("timeout"),
			ex => Result.Critical($"Critical: {ex.Message}"));

		Assert.Equal(Severity.Critical, result.Severity);
		Assert.Contains("Critical: timeout", result.Message);
	}

	[Fact]
	public async Task TryAsync_With_Async_Custom_Handler()
	{
		var result = await Result.TryAsync(
			() => throw new Exception("async timeout"),
			ex => Task.FromResult(Result.Critical($"Async: {ex.Message}")));

		Assert.Equal(Severity.Critical, result.Severity);
		Assert.Contains("Async: async timeout", result.Message);
	}

	// ============================================================
	// TRY ASYNC — GENERIC
	// ============================================================

	[Fact]
	public async Task TryAsync_Generic_Success_Returns_Data()
	{
		var result = await Result.TryAsync(() => Task.FromResult(Result.Ok<string>("hello")));
		Assert.True(result.Status);
		Assert.Equal("hello", result.Data);
	}

	[Fact]
	public async Task TryAsync_Generic_Exception_Returns_Error()
	{
		Task<IReturn<string>> ThrowingFunc() => throw new Exception("async generic fail");
		var result = await Result.TryAsync(ThrowingFunc);
		Assert.False(result.Status);
		Assert.Equal("async generic fail", result.Message);
	}

	[Fact]
	public async Task TryAsync_Generic_With_Sync_Handler()
	{
		Task<IReturn<string>> ThrowingFunc() => throw new Exception("generic async");
		var result = await Result.TryAsync(
			ThrowingFunc,
			ex => Result.Fail<string>($"Handled: {ex.Message}"));

		Assert.False(result.Status);
		Assert.Contains("Handled: generic async", result.Message);
	}

	[Fact]
	public async Task TryAsync_Generic_With_Async_Handler()
	{
		Task<IReturn<string>> ThrowingFunc() => throw new Exception("async generic");
		var result = await Result.TryAsync(
			ThrowingFunc,
			ex => Task.FromResult(Result.Fail<string>($"Async: {ex.Message}")));

		Assert.False(result.Status);
		Assert.Contains("Async: async generic", result.Message);
	}
}
