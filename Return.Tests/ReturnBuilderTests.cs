#pragma warning disable CS1591
using System;
using Return.Abstract;
using Return.Factory;
using Xunit;

namespace Return.Tests;

public class ReturnBuilderTests
{
	// ============================================================
	// NON-GENERIC BUILDER
	// ============================================================

	[Fact]
	public void Build_Default_Is_Success()
	{
		var result = Result.Create().Build();
		Assert.True(result.Status);
		Assert.Equal(Severity.Success, result.Severity);
	}

	[Fact]
	public void WithSuccess_Sets_Status_And_Message()
	{
		var result = Result.Create().WithSuccess("All good").Build();
		Assert.True(result.Status);
		Assert.Equal(Severity.Success, result.Severity);
		Assert.Equal("All good", result.Message);
	}

	[Fact]
	public void WithError_Sets_False_Status()
	{
		var result = Result.Create().WithError("Something wrong").Build();
		Assert.False(result.Status);
		Assert.Equal(Severity.Error, result.Severity);
		Assert.Equal("Something wrong", result.Message);
	}

	[Fact]
	public void WithWarning_Sets_Warning_Severity()
	{
		var result = Result.Create().WithWarning("Be careful").Build();
		Assert.True(result.Status);
		Assert.Equal(Severity.Warning, result.Severity);
		Assert.Equal("Be careful", result.Message);
	}

	[Fact]
	public void WithCritical_Sets_Critical_Severity()
	{
		var result = Result.Create().WithCritical("System down").Build();
		Assert.False(result.Status);
		Assert.Equal(Severity.Critical, result.Severity);
		Assert.Equal("System down", result.Message);
	}

	[Fact]
	public void WithErrorCode_Sets_ErrorCode()
	{
		var result = Result.Create()
			.WithError("Not found")
			.WithErrorCode(ReturnErrorCode.NotFound)
			.Build();

		Assert.Equal((int)ReturnErrorCode.NotFound, result.ErrorCode);
	}

	[Fact]
	public void WithErrorCode_Int_Sets_ErrorCode()
	{
		var result = Result.Create()
			.WithError("Custom error")
			.WithErrorCode(7001)
			.Build();

		Assert.Equal(7001, result.ErrorCode);
	}

	[Fact]
	public void WithException_Sets_Exception()
	{
		var ex = new InvalidOperationException("test");
		var result = Result.Create()
			.WithError("Error with exception")
			.WithException(ex)
			.Build();

		Assert.Same(ex, result.Exception);
	}

	[Fact]
	public void WithTraceId_Sets_Context()
	{
		var result = Result.Create()
			.WithSuccess("ok")
			.WithTraceId("trace-123")
			.Build();

		Assert.NotNull(result.Context);
		Assert.Equal("trace-123", result.Context.TraceId);
	}

	[Fact]
	public void WithTraceId_AutoGenerates_Guid()
	{
		var result = Result.Create()
			.WithSuccess()
			.WithTraceId()
			.Build();

		Assert.NotNull(result.Context);
		Assert.False(string.IsNullOrEmpty(result.Context.TraceId));
	}

	[Fact]
	public void WithTimestamp_Sets_Timestamp()
	{
		var before = DateTime.UtcNow;
		var result = Result.Create()
			.WithSuccess()
			.WithTimestamp()
			.Build();
		var after = DateTime.UtcNow;

		Assert.NotNull(result.Context);
		Assert.InRange(result.Context.Timestamp!.Value, before, after);
	}

	[Fact]
	public void WithContext_Sets_Metadata()
	{
		var result = Result.Create()
			.WithSuccess()
			.WithContext("userId", 42)
			.Build();

		Assert.NotNull(result.Context);
		Assert.True(result.Context.Metadata.ContainsKey("userId"));
		Assert.Equal(42, result.Context.Metadata["userId"]);
	}

	[Fact]
	public void WithSeverity_Overrides_Status()
	{
		var result = Result.Create()
			.WithSeverity(Severity.Warning)
			.Build();

		Assert.True(result.Status);
		Assert.Equal(Severity.Warning, result.Severity);
	}

	[Fact]
	public void Full_Chain_NonGeneric()
	{
		var result = Result.Create()
			.WithCritical("Fatal error")
			.WithErrorCode(ReturnErrorCode.DatabaseError)
			.WithException(new Exception("DB conn failed"))
			.WithTraceId("trace-abc")
			.WithTimestamp()
			.WithContext("server", "db1")
			.Build();

		Assert.False(result.Status);
		Assert.Equal(Severity.Critical, result.Severity);
		Assert.Equal("Fatal error", result.Message);
		Assert.Equal((int)ReturnErrorCode.DatabaseError, result.ErrorCode);
		Assert.NotNull(result.Exception);
		Assert.Equal("trace-abc", result.Context!.TraceId);
		Assert.Equal("db1", result.Context.Metadata["server"]);
	}

	// ============================================================
	// GENERIC BUILDER (via WithData)
	// ============================================================

	[Fact]
	public void WithData_Returns_Generic_Result()
	{
		var result = Result.Create()
			.WithData(42)
			.Build();

		Assert.True(result.Status);
		Assert.Equal(42, result.Data);
	}

	[Fact]
	public void WithData_WithMessage()
	{
		var result = Result.Create()
			.WithData("hello")
			.WithMessage("Got it")
			.Build();

		Assert.True(result.Status);
		Assert.Equal("hello", result.Data);
		Assert.Equal("Got it", result.Message);
	}

	[Fact]
	public void WithData_WithError()
	{
		var result = Result.Create()
			.WithData("test")
			.WithError("Failed to process")
			.Build();

		Assert.False(result.Status);
		Assert.Equal(Severity.Error, result.Severity);
		Assert.Equal("test", result.Data);
	}

	[Fact]
	public void WithData_WithWarning()
	{
		var result = Result.Create()
			.WithData(100)
			.WithWarning("Low balance")
			.Build();

		Assert.True(result.Status);
		Assert.Equal(Severity.Warning, result.Severity);
		Assert.Equal(100, result.Data);
	}

	[Fact]
	public void WithData_WithCritical()
	{
		var result = Result.Create()
			.WithData("data")
			.WithCritical("System crashed")
			.Build();

		Assert.False(result.Status);
		Assert.Equal(Severity.Critical, result.Severity);
	}

	[Fact]
	public void WithData_WithErrorCode_And_TraceId()
	{
		var result = Result.Create()
			.WithData("user123")
			.WithSuccess("User loaded")
			.WithErrorCode(ReturnErrorCode.None)
			.WithTraceId("trace-456")
			.Build();

		Assert.True(result.Status);
		Assert.Equal("user123", result.Data);
		Assert.Equal("trace-456", result.Context!.TraceId);
	}

	[Fact]
	public void WithData_Chain_Data_Override()
	{
		var result = Result.Create()
			.WithData("first")
			.WithData("second")
			.Build();

		Assert.Equal("second", result.Data);
	}

	[Fact]
	public void WithData_Full_Chain()
	{
		var result = Result.Create()
			.WithData(99)
			.WithWarning("Deprecated API")
			.WithErrorCode(6001)
			.WithTraceId()
			.WithContext("version", "1.0")
			.Build();

		Assert.True(result.Status);
		Assert.Equal(Severity.Warning, result.Severity);
		Assert.Equal(99, result.Data);
		Assert.Equal(6001, result.ErrorCode);
		Assert.NotNull(result.Context);
		Assert.Equal("1.0", result.Context.Metadata["version"]);
	}
}
