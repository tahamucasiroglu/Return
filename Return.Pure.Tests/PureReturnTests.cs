using Xunit;
using Return.Pure.Abstract;
using Return.Pure.Caching;
using Return.Pure.Concrete;
using Return.Pure.Factory;

namespace Return.Pure.Tests;

public class PureReturnTests
{
	// ============================================================
	// SUCCESS RETURN
	// ============================================================

	[Fact]
	public void SuccessReturn_Default_HasCorrectValues()
	{
		var result = new SuccessReturn();
		Assert.True(result.Status);
		Assert.Null(result.Message);
		Assert.Null(result.Exception);
	}

	[Fact]
	public void SuccessReturn_WithMessage_SetsMessage()
	{
		var result = new SuccessReturn("test message");
		Assert.True(result.Status);
		Assert.Equal("test message", result.Message);
	}

	[Fact]
	public void SuccessReturnT_WithData_SetsData()
	{
		var result = new SuccessReturn<string>("hello");
		Assert.True(result.Status);
		Assert.Equal("hello", result.Data);
		Assert.False(result.IsDataNull);
		Assert.True(result.IsDataNotNull);
		Assert.True(result.CheckStatusAndData);
	}

	[Fact]
	public void SuccessReturnT_DefaultData_IsNull()
	{
		var result = new SuccessReturn<string>();
		Assert.Null(result.Data);
		Assert.True(result.IsDataNull);
		Assert.False(result.IsDataNotNull);
		Assert.False(result.CheckStatusAndData);
	}

	[Fact]
	public void SuccessReturnT_ImplicitConversion()
	{
		SuccessReturn<string> result = "auto";
		Assert.Equal("auto", result.Data);
		Assert.True(result.Status);
	}

	[Fact]
	public void SuccessReturnT_WithDataAndMessage()
	{
		var result = new SuccessReturn<int>(42, "the answer");
		Assert.Equal(42, result.Data);
		Assert.Equal("the answer", result.Message);
		Assert.True(result.Status);
	}

	// ============================================================
	// ERROR RETURN
	// ============================================================

	[Fact]
	public void ErrorReturn_Default_HasCorrectValues()
	{
		var result = new ErrorReturn();
		Assert.False(result.Status);
		Assert.Null(result.Message);
	}

	[Fact]
	public void ErrorReturn_WithMessage_SetsMessage()
	{
		var result = new ErrorReturn("error msg");
		Assert.False(result.Status);
		Assert.Equal("error msg", result.Message);
	}

	[Fact]
	public void ErrorReturn_WithException_SetsException()
	{
		var ex = new InvalidOperationException("test");
		var result = new ErrorReturn(ex);
		Assert.False(result.Status);
		Assert.Same(ex, result.Exception);
	}

	[Fact]
	public void ErrorReturnT_WithDataAndMessage()
	{
		var result = new ErrorReturn<int>(42, "hata");
		Assert.False(result.Status);
		Assert.Equal(42, result.Data);
		Assert.Equal("hata", result.Message);
	}

	// ============================================================
	// CACHE
	// ============================================================

	[Fact]
	public void ReturnCache_Success_IsSameInstance()
	{
		var a = ReturnCache.Success;
		var b = ReturnCache.Success;
		Assert.Same(a, b);
		Assert.True(a.Status);
	}

	[Fact]
	public void ReturnCache_Error_IsSameInstance()
	{
		var a = ReturnCache.Error;
		var b = ReturnCache.Error;
		Assert.Same(a, b);
		Assert.False(a.Status);
	}

	// ============================================================
	// FACTORY — Result.Ok / Result.Fail
	// ============================================================

	[Fact]
	public void Result_Ok_ReturnsSuccess()
	{
		var result = Result.Ok();
		Assert.True(result.Status);
	}

	[Fact]
	public void Result_Ok_Message_SetsMessage()
	{
		var result = Result.Ok("info");
		Assert.Equal("info", result.Message);
	}

	[Fact]
	public void Result_Ok_T_ReturnsTypedSuccess()
	{
		var result = Result.Ok(42);
		Assert.True(result.Status);
		Assert.Equal(42, result.Data);
	}

	[Fact]
	public void Result_Ok_T_Message_SetsBoth()
	{
		var result = Result.Ok("data", "msg");
		Assert.Equal("data", result.Data);
		Assert.Equal("msg", result.Message);
	}

	[Fact]
	public void Result_Fail_Message_ReturnsError()
	{
		var result = Result.Fail("err");
		Assert.False(result.Status);
		Assert.Equal("err", result.Message);
	}

	[Fact]
	public void Result_Fail_Exception_ReturnsError()
	{
		var ex = new Exception("boom");
		var result = Result.Fail(ex);
		Assert.False(result.Status);
		Assert.Same(ex, result.Exception);
	}

	[Fact]
	public void Result_Fail_T_Message_ReturnsTypedError()
	{
		var result = Result.Fail<int>("err");
		Assert.False(result.Status);
		Assert.Equal("err", result.Message);
	}

	// ============================================================
	// EQUALITY
	// ============================================================

	[Fact]
	public void SuccessReturn_Equals_SameData()
	{
		var a = new SuccessReturn<string>("data");
		var b = new SuccessReturn<string>("data");
		Assert.Equal(a, b);
	}

	[Fact]
	public void ErrorReturn_NotEquals_DifferentMessage()
	{
		var a = new ErrorReturn("msg1");
		var b = new ErrorReturn("msg2");
		Assert.NotEqual(a, b);
	}

	// ============================================================
	// TOSTRING
	// ============================================================

	[Fact]
	public void SuccessReturn_ToString_ContainsStatus()
	{
		var result = new SuccessReturn();
		Assert.Contains("True", result.ToString());
	}

	[Fact]
	public void ErrorReturn_ToString_ContainsMessage()
	{
		var result = new ErrorReturn("test msg");
		Assert.Contains("test msg", result.ToString()!);
	}

	// ============================================================
	// NO HOOKS — verify zero overhead (no side effects)
	// ============================================================

	[Fact]
	public void Constructor_HasNoSideEffects()
	{
		// Pure package has no hooks — creating instances should never throw
		var s = new SuccessReturn();
		var e = new ErrorReturn();
		var st = new SuccessReturn<int>(1);
		var et = new ErrorReturn<int>(2, "msg", null);

		Assert.True(s.Status);
		Assert.False(e.Status);
		Assert.Equal(1, st.Data);
		Assert.Equal(2, et.Data);
	}

	// ============================================================
	// IRETURN INTERFACE CASTING
	// ============================================================

	[Fact]
	public void SuccessReturn_Implements_IReturn()
	{
		IReturn result = new SuccessReturn("ok");
		Assert.True(result.Status);
		Assert.Equal("ok", result.Message);
	}

	[Fact]
	public void ErrorReturnT_Implements_IReturnT()
	{
		IReturn<string> result = new ErrorReturn<string>(default, "fail", null);
		Assert.False(result.Status);
		Assert.Equal("fail", result.Message);
		Assert.True(result.IsDataNull);
	}
}
