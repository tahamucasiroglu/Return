using System.Globalization;
using Return.Abstract;
using Return.Concrete;
using Return.Factory;
using Return.Localization;
using Return.Structs;
using Xunit;

namespace Return.Tests;

public class ReturnErrorCodeTests
{
	[Fact]
	public void ErrorCode_IsNull_ByDefault_ErrorReturn()
	{
		var result = new ErrorReturn("test");
		Assert.Null(result.ErrorCode);
	}

	[Fact]
	public void ErrorCode_IsNull_ByDefault_SuccessReturn()
	{
		var result = new SuccessReturn("ok");
		Assert.Null(result.ErrorCode);
	}

	[Fact]
	public void ErrorCode_IsSet_WhenProvided_Enum()
	{
		var result = new ErrorReturn(ReturnErrorCode.NotFound);
		Assert.Equal(1001, result.ErrorCode);
	}

	[Fact]
	public void ErrorCode_IsSet_WhenProvided_Int()
	{
		var result = new ErrorReturn(9999, "custom", null);
		Assert.Equal(9999, result.ErrorCode);
	}

	[Fact]
	public void ErrorCode_IsSet_CriticalReturn()
	{
		var result = new CriticalReturn(ReturnErrorCode.DatabaseError);
		Assert.Equal(4001, result.ErrorCode);
	}

	[Fact]
	public void ErrorCode_IsSet_WarningReturn()
	{
		var result = new WarningReturn(ReturnErrorCode.InvalidFormat);
		Assert.Equal(2002, result.ErrorCode);
	}

	[Fact]
	public void ErrorCode_IsSet_ErrorReturnT()
	{
		var result = new ErrorReturn<string>(ReturnErrorCode.NotFound);
		Assert.Equal(1001, result.ErrorCode);
		Assert.False(result.Status);
	}

	[Fact]
	public void ErrorCode_IsSet_SuccessReturnT()
	{
		var result = new SuccessReturn<int>(42, ReturnErrorCode.None);
		Assert.Equal(0, result.ErrorCode);
		Assert.True(result.Status);
		Assert.Equal(42, result.Data);
	}

	[Fact]
	public void Message_Resolved_FromLocalization_WhenErrorCodeSet()
	{
		var origCulture = CultureInfo.CurrentUICulture;
		try
		{
			CultureInfo.CurrentUICulture = new CultureInfo("tr");
			ReturnLocalization.ClearOverrides();
			var result = new ErrorReturn(ReturnErrorCode.NotFound);
			Assert.Equal("Kaynak bulunamadı", result.Message);
		}
		finally
		{
			CultureInfo.CurrentUICulture = origCulture;
			ReturnLocalization.ClearOverrides();
		}
	}

	[Fact]
	public void Message_Explicit_Wins_OverLocalization()
	{
		var origCulture = CultureInfo.CurrentUICulture;
		try
		{
			CultureInfo.CurrentUICulture = new CultureInfo("tr");
			ReturnLocalization.ClearOverrides();
			var result = new ErrorReturn(ReturnErrorCode.NotFound, "custom message");
			Assert.Equal("custom message", result.Message);
			Assert.Equal(1001, result.ErrorCode);
		}
		finally
		{
			CultureInfo.CurrentUICulture = origCulture;
			ReturnLocalization.ClearOverrides();
		}
	}

	[Fact]
	public void Result_Fail_WithErrorCode_SetsCode()
	{
		var result = Result.Fail(ReturnErrorCode.ValidationError);
		Assert.Equal(2001, result.ErrorCode);
		Assert.False(result.Status);
	}

	[Fact]
	public void Result_Fail_T_WithErrorCode_SetsCode()
	{
		var result = Result.Fail<int>(ReturnErrorCode.NotFound);
		Assert.Equal(1001, result.ErrorCode);
		Assert.False(result.Status);
	}

	[Fact]
	public void Result_Critical_WithErrorCode_SetsCode()
	{
		var result = Result.Critical(ReturnErrorCode.DatabaseError);
		Assert.Equal(4001, result.ErrorCode);
		Assert.Equal(Severity.Critical, result.Severity);
	}

	[Fact]
	public void Result_Warn_WithErrorCode_SetsCode()
	{
		var result = Result.Warn(ReturnErrorCode.InvalidFormat);
		Assert.Equal(2002, result.ErrorCode);
		Assert.True(result.Status);
	}

	[Fact]
	public void ErrorCode_OnStruct_IsNull_ByDefault()
	{
		var s = new ErrorReturnStruct();
		Assert.Null(s.ErrorCode);
	}

	[Fact]
	public void ErrorCode_OnStruct_CanBeSet()
	{
		var s = new ErrorReturnStruct(ErrorCode: 1001);
		Assert.Equal(1001, s.ErrorCode);
	}

	[Fact]
	public void ErrorCode_OnStructT_IsNull_ByDefault()
	{
		var s = new ErrorReturnStruct<string>();
		Assert.Null(s.ErrorCode);
	}

	[Fact]
	public void Enum_Values_AreCorrect()
	{
		Assert.Equal(0, (int)ReturnErrorCode.None);
		Assert.Equal(1001, (int)ReturnErrorCode.NotFound);
		Assert.Equal(2001, (int)ReturnErrorCode.ValidationError);
		Assert.Equal(3001, (int)ReturnErrorCode.Unauthorized);
		Assert.Equal(4001, (int)ReturnErrorCode.DatabaseError);
		Assert.Equal(5001, (int)ReturnErrorCode.BusinessRuleViolation);
		Assert.Equal(9001, (int)ReturnErrorCode.Unknown);
	}

	[Fact]
	public void Combine_Propagates_FirstErrorCode()
	{
		var r1 = Result.Ok();
		var r2 = Result.Fail(ReturnErrorCode.NotFound);
		var r3 = Result.Fail(ReturnErrorCode.ValidationError);

		var combined = Result.Combine(r1, r2, r3);
		Assert.Equal(1001, combined.ErrorCode);
	}
}
