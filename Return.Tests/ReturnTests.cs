using Xunit;
using Return.Abstract;
using Return.Caching;
using Return.Concrete;
using Return.Extensions;
using Return.Factory;
using Return.Hooks;
using Return.Models;
using Return.Structs;

namespace Return.Tests;

public class ReturnTests
{
	public ReturnTests()
	{
		ReturnHooks.OnCreated = null;
	}

	// ============================================================
	// SUCCESS RETURN
	// ============================================================

	[Fact]
	public void SuccessReturn_Default_HasCorrectValues()
	{
		var result = new SuccessReturn();
		Assert.True(result.Status);
		Assert.Equal(Severity.Success, result.Severity);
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
	public void ErrorReturn_Default_HasCorrectValues()
	{
		var result = new ErrorReturn();
		Assert.False(result.Status);
		Assert.Equal(Severity.Error, result.Severity);
	}

	[Fact]
	public void ErrorReturn_WithMessage_SetsMessage()
	{
		var result = new ErrorReturn("error msg");
		Assert.Equal("error msg", result.Message);
	}

	[Fact]
	public void ErrorReturnT_WithMessage_SetsMessage()
	{
		var result = new ErrorReturn<string>(default(string), "hata", null);
		Assert.False(result.Status);
		Assert.Equal("hata", result.Message);
		Assert.Equal(Severity.Error, result.Severity);
	}

	// ============================================================
	// WARNING RETURN
	// ============================================================

	[Fact]
	public void WarningReturn_Default_HasCorrectValues()
	{
		var result = new WarningReturn();
		Assert.True(result.Status);
		Assert.Equal(Severity.Warning, result.Severity);
	}

	[Fact]
	public void WarningReturn_WithMessage_SetsMessage()
	{
		var result = new WarningReturn("disk dolmak üzere");
		Assert.True(result.Status);
		Assert.Equal(Severity.Warning, result.Severity);
		Assert.Equal("disk dolmak üzere", result.Message);
	}

	[Fact]
	public void WarningReturnT_WithData_SetsData()
	{
		var result = new WarningReturn<int>(42, "threshold接近");
		Assert.True(result.Status);
		Assert.Equal(42, result.Data);
		Assert.Equal(Severity.Warning, result.Severity);
		Assert.Equal("threshold接近", result.Message);
	}

	[Fact]
	public void WarningReturnStruct_Default_HasCorrectValues()
	{
		var result = new WarningReturnStruct();
		Assert.True(result.Status);
		Assert.Equal(Severity.Warning, result.Severity);
	}

	[Fact]
	public void WarningReturnStructT_WithData_Works()
	{
		var result = new WarningReturnStruct<string>("data", "uyarı");
		Assert.True(result.Status);
		Assert.Equal("data", result.Data);
		Assert.Equal(Severity.Warning, result.Severity);
	}

	// ============================================================
	// CRITICAL RETURN
	// ============================================================

	[Fact]
	public void CriticalReturn_Default_HasCorrectValues()
	{
		var result = new CriticalReturn();
		Assert.False(result.Status);
		Assert.Equal(Severity.Critical, result.Severity);
	}

	[Fact]
	public void CriticalReturn_WithMessageAndException_SetsAll()
	{
		var ex = new InvalidOperationException("db down");
		var result = new CriticalReturn("DB bağlantısı koptu", ex);
		Assert.False(result.Status);
		Assert.Equal(Severity.Critical, result.Severity);
		Assert.Equal("DB bağlantısı koptu", result.Message);
		Assert.Same(ex, result.Exception);
	}

	[Fact]
	public void CriticalReturnT_WithMessage_SetsMessage()
	{
		var result = new CriticalReturn<string>(default(string), "sistem çöktü", null);
		Assert.False(result.Status);
		Assert.Equal(Severity.Critical, result.Severity);
		Assert.Equal("sistem çöktü", result.Message);
	}

	[Fact]
	public void CriticalReturnStruct_Default_HasCorrectValues()
	{
		var result = new CriticalReturnStruct();
		Assert.False(result.Status);
		Assert.Equal(Severity.Critical, result.Severity);
	}

	[Fact]
	public void CriticalReturnStructT_WithData_Works()
	{
		var result = new CriticalReturnStruct<string>("data", "critical msg");
		Assert.False(result.Status);
		Assert.Equal(Severity.Critical, result.Severity);
		Assert.Equal("data", result.Data);
	}

	// ============================================================
	// STRUCT VARIANTS
	// ============================================================

	[Fact]
	public void SuccessReturnStruct_Default_HasCorrectValues()
	{
		var result = new SuccessReturnStruct();
		Assert.True(result.Status);
		Assert.Equal(Severity.Success, result.Severity);
		Assert.Null(result.Message);
	}

	[Fact]
	public void ErrorReturnStruct_Default_HasCorrectValues()
	{
		var result = new ErrorReturnStruct();
		Assert.False(result.Status);
		Assert.Equal(Severity.Error, result.Severity);
	}

	[Fact]
	public void SuccessReturnStructT_WithData_Works()
	{
		var result = new SuccessReturnStruct<int>(42);
		Assert.True(result.Status);
		Assert.Equal(42, result.Data);
		Assert.True(result.IsDataNotNull);
		Assert.False(result.IsDataNull);
		Assert.True(result.CheckStatusAndData);
	}

	[Fact]
	public void SuccessReturnStructT_ImplicitConversion()
	{
		SuccessReturnStruct<string> result = "test";
		Assert.Equal("test", result.Data);
	}

	[Fact]
	public void ErrorReturnStructT_WithMessage_Works()
	{
		var result = new ErrorReturnStruct<string>(Message: "hata");
		Assert.False(result.Status);
		Assert.Equal("hata", result.Message);
	}

	// ============================================================
	// NULL DATA MODELS
	// ============================================================

	[Fact]
	public void NullDataErrorT_Default_HasNullDataAndErrorSeverity()
	{
		var result = new NullDataError<string>("bulunamadı");
		Assert.False(result.Status);
		Assert.Null(result.Data);
		Assert.Equal(Severity.Error, result.Severity);
		Assert.Equal("bulunamadı", result.Message);
		Assert.Null(result.Exception);
	}

	[Fact]
	public void NullDataSuccessT_Default_HasNullDataAndWarningSeverity()
	{
		var result = new NullDataSuccess<string>("veri yok");
		Assert.True(result.Status);
		Assert.Null(result.Data);
		Assert.Equal(Severity.Warning, result.Severity);
		Assert.Equal("veri yok", result.Message);
	}

	[Fact]
	public void NullDataErrorT_FromIReturn_CopiesMessageAndException()
	{
		var ex = new ArgumentException("test");
		var original = new ErrorReturn("original msg", ex);
		var result = new NullDataError<string>(original);
		Assert.Equal("original msg", result.Message);
		Assert.Same(ex, result.Exception);
	}

	[Fact]
	public void NullDataErrorT_WithException_SetsException()
	{
		var ex = new InvalidOperationException("test");
		var result = new NullDataError<string>("msg", ex);
		Assert.Same(ex, result.Exception);
	}

	// ============================================================
	// SEVERITY MAPPING
	// ============================================================

	[Theory]
	[InlineData(typeof(SuccessReturn), Severity.Success)]
	[InlineData(typeof(ErrorReturn), Severity.Error)]
	[InlineData(typeof(WarningReturn), Severity.Warning)]
	[InlineData(typeof(CriticalReturn), Severity.Critical)]
	public void Severity_IsCorrectPerType(Type type, Severity expected)
	{
		var instance = (IReturn)Activator.CreateInstance(type)!;
		Assert.Equal(expected, instance.Severity);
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
	// FACTORY — Result.Ok / Fail / Warn / Critical
	// ============================================================

	[Fact]
	public void Result_Ok_ReturnsSuccess()
	{
		var result = Result.Ok();
		Assert.True(result.Status);
		Assert.Equal(Severity.Success, result.Severity);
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
		Assert.Equal(Severity.Error, result.Severity);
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

	[Fact]
	public void Result_Warn_Message_ReturnsWarning()
	{
		var result = Result.Warn(" dikkat");
		Assert.True(result.Status);
		Assert.Equal(Severity.Warning, result.Severity);
		Assert.Equal(" dikkat", result.Message);
	}

	[Fact]
	public void Result_Warn_T_ReturnsTypedWarning()
	{
		var result = Result.Warn<string>("uyarı mesajı");
		Assert.True(result.Status);
		Assert.Equal(Severity.Warning, result.Severity);
	}

	[Fact]
	public void Result_Critical_Message_ReturnsCritical()
	{
		var result = Result.Critical("crash");
		Assert.False(result.Status);
		Assert.Equal(Severity.Critical, result.Severity);
		Assert.Equal("crash", result.Message);
	}

	[Fact]
	public void Result_Critical_Exception_ReturnsCritical()
	{
		var ex = new Exception("fatal");
		var result = Result.Critical(ex);
		Assert.False(result.Status);
		Assert.Equal(Severity.Critical, result.Severity);
		Assert.Same(ex, result.Exception);
	}

	[Fact]
	public void Result_Critical_T_Message_ReturnsTypedCritical()
	{
		var result = Result.Critical<int>("system down");
		Assert.False(result.Status);
		Assert.Equal(Severity.Critical, result.Severity);
	}

	// ============================================================
	// EXTENSION METHODS
	// ============================================================

	[Fact]
	public void IsSuccess_True_OnSuccessReturn()
	{
		var result = new SuccessReturn();
		Assert.True(result.IsSuccess());
		Assert.False(result.IsError());
	}

	[Fact]
	public void IsError_True_OnErrorReturn()
	{
		var result = new ErrorReturn();
		Assert.True(result.IsError());
		Assert.False(result.IsSuccess());
	}

	[Fact]
	public void GetDataOrDefault_ReturnsData_WhenNotNull()
	{
		var result = new SuccessReturn<string>("hello");
		Assert.Equal("hello", result.GetDataOrDefault());
	}

	[Fact]
	public void GetDataOrDefault_ReturnsDefault_WhenNull()
	{
		var result = new SuccessReturn<string>();
		Assert.Equal("fallback", result.GetDataOrDefault("fallback"));
	}

	[Fact]
	public void GetDataOrDefault_ReturnsDefault_WhenNoArgAndNull()
	{
		var result = new SuccessReturn<string>();
		Assert.Null(result.GetDataOrDefault());
	}

	[Fact]
	public void Match_OnSuccess_CallsSuccessFunc()
	{
		var result = new SuccessReturn<string>("data");
		var output = result.Match(
			data => $"ok: {data}",
			err => $"err: {err.Message}"
		);
		Assert.Equal("ok: data", output);
	}

	[Fact]
	public void Match_OnError_CallsErrorFunc()
	{
		var result = new ErrorReturn("fail");
		var output = result.Match(
			r => "ok",
			r => $"err: {r.Message}"
		);
		Assert.Equal("err: fail", output);
	}

	[Fact]
	public void Match_Typed_OnError_CallsErrorFunc()
	{
		var result = new ErrorReturn<string>(default(string), "fail", null);
		var output = result.Match(
			data => $"ok: {data}",
			err => $"err: {err.Message}"
		);
		Assert.Equal("err: fail", output);
	}

	[Fact]
	public void OnSuccess_Called_OnSuccess()
	{
		var result = new SuccessReturn();
		string? captured = null;
		result.OnSuccess(r => captured = "called");
		Assert.Equal("called", captured);
	}

	[Fact]
	public void OnSuccess_NotCalled_OnError()
	{
		var result = new ErrorReturn();
		string? captured = null;
		result.OnSuccess(r => captured = "called");
		Assert.Null(captured);
	}

	[Fact]
	public void OnSuccess_T_Called_OnSuccess()
	{
		var result = new SuccessReturn<string>("data");
		string? captured = null;
		result.OnSuccess(d => captured = d);
		Assert.Equal("data", captured);
	}

	[Fact]
	public void OnError_Called_OnError()
	{
		var result = new ErrorReturn("msg");
		string? captured = null;
		result.OnError(r => captured = r.Message);
		Assert.Equal("msg", captured);
	}

	[Fact]
	public void OnError_NotCalled_OnSuccess()
	{
		var result = new SuccessReturn();
		string? captured = null;
		result.OnError(r => captured = "called");
		Assert.Null(captured);
	}

	[Fact]
	public void OnError_T_Called_OnError()
	{
		var result = new ErrorReturn<string>(default(string), "err", null);
		string? captured = null;
		result.OnError(r => captured = r.Message);
		Assert.Equal("err", captured);
	}

	[Fact]
	public void Chaining_OnSuccess_OnError()
	{
		var result = new SuccessReturn();
		bool successCalled = false;
		bool errorCalled = false;
		result.OnSuccess(r => successCalled = true)
			  .OnError(r => errorCalled = true);
		Assert.True(successCalled);
		Assert.False(errorCalled);
	}

	// ============================================================
	// RETURN HOOKS
	// ============================================================

	[Fact]
	public void ReturnHooks_NotifyCreated_InvokesCallback()
	{
		IReturn? captured = null;
		ReturnHooks.OnCreated = r => captured = r;
		try
		{
			var result = new ErrorReturn("hook test");
			Assert.NotNull(captured);
			Assert.False(captured.Status);
			Assert.Equal("hook test", captured.Message);
		}
		finally
		{
			ReturnHooks.OnCreated = null;
		}
	}

	[Fact]
	public void ReturnHooks_Null_DoesNotThrow()
	{
		ReturnHooks.OnCreated = null;
		var result = new SuccessReturn(); // should not throw
		Assert.True(result.Status);
	}

	[Fact]
	public void ReturnHooks_Factory_TriggersHook()
	{
		IReturn? captured = null;
		ReturnHooks.OnCreated = r => captured = r;
		try
		{
			Result.Fail("factory hook");
			Assert.NotNull(captured);
			Assert.Equal("factory hook", captured.Message);
		}
		finally
		{
			ReturnHooks.OnCreated = null;
		}
	}

	[Fact]
	public void ReturnHooks_Warning_TriggersHook()
	{
		IReturn? captured = null;
		ReturnHooks.OnCreated = r => captured = r;
		try
		{
			new WarningReturn("uyarı");
			Assert.NotNull(captured);
			Assert.Equal(Severity.Warning, captured.Severity);
		}
		finally
		{
			ReturnHooks.OnCreated = null;
		}
	}

	[Fact]
	public void ReturnHooks_Critical_TriggersHook()
	{
		IReturn? captured = null;
		ReturnHooks.OnCreated = r => captured = r;
		try
		{
			new CriticalReturn("kritik");
			Assert.NotNull(captured);
			Assert.Equal(Severity.Critical, captured.Severity);
		}
		finally
		{
			ReturnHooks.OnCreated = null;
		}
	}

	// ============================================================
	// EQUALITY & RECORD BEHAVIOR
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

	[Fact]
	public void Struct_Equals_SameData()
	{
		var a = new SuccessReturnStruct<string>("data");
		var b = new SuccessReturnStruct<string>("data");
		Assert.Equal(a, b);
	}

	[Fact]
	public void WarningReturn_Equals_SameMessage()
	{
		var a = new WarningReturn("uyarı");
		var b = new WarningReturn("uyarı");
		Assert.Equal(a, b);
	}

	[Fact]
	public void CriticalReturn_Equals_SameMessage()
	{
		var a = new CriticalReturn("crash");
		var b = new CriticalReturn("crash");
		Assert.Equal(a, b);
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
		var str = result.ToString()!;
		Assert.Contains("test msg", str);
	}
}
