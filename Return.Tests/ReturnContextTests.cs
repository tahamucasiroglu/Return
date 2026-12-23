using System;
using System.Collections.Generic;
using System.Linq;
using Return.Abstract;
using Return.Context;
using Return.Extensions;
using Return.Factory;
using Return.Structs;
using Xunit;

namespace Return.Tests;

public class ReturnContextTests
{
	// ============================================================
	// WithTraceId
	// ============================================================

	[Fact]
	public void WithTraceId_Sets_TraceId()
	{
		var result = Result.Fail("error").WithTraceId("test-trace-123");
		Assert.Equal("test-trace-123", result.GetTraceId());
	}

	[Fact]
	public void WithTraceId_AutoGenerates_Guid_When_Null()
	{
		var result = Result.Fail("error").WithTraceId();
		Assert.NotNull(result.GetTraceId());
		Assert.NotEmpty(result.GetTraceId()!);
	}

	[Fact]
	public void WithTraceId_Preserves_Status_And_Message()
	{
		var result = Result.Fail("error").WithTraceId("trace-1");
		Assert.False(result.Status);
		Assert.Equal("error", result.Message);
	}

	// ============================================================
	// WithTimestamp
	// ============================================================

	[Fact]
	public void WithTimestamp_Sets_Timestamp()
	{
		var ts = new DateTime(2025, 6, 15, 12, 0, 0, DateTimeKind.Utc);
		var result = Result.Ok().WithTimestamp(ts);
		Assert.Equal(ts, result.GetTimestamp());
	}

	[Fact]
	public void WithTimestamp_AutoGenerates_UtcNow_When_Null()
	{
		var before = DateTime.UtcNow;
		var result = Result.Ok().WithTimestamp();
		var after = DateTime.UtcNow;
		Assert.NotNull(result.GetTimestamp());
		Assert.InRange(result.GetTimestamp()!.Value, before, after);
	}

	// ============================================================
	// WithContext (metadata)
	// ============================================================

	[Fact]
	public void WithContext_Adds_Metadata()
	{
		var result = Result.Fail("error").WithContext("userId", 42);
		Assert.Equal(42, result.GetContext("userId"));
	}

	[Fact]
	public void WithContext_Preserves_Existing_Metadata()
	{
		var result = Result.Fail("error")
			.WithContext("userId", 42)
			.WithContext("tenant", "acme");

		Assert.Equal(42, result.GetContext("userId"));
		Assert.Equal("acme", result.GetContext("tenant"));
	}

	// ============================================================
	// Get methods return null when not set
	// ============================================================

	[Fact]
	public void GetTraceId_Returns_Null_When_Not_Set()
	{
		var result = Result.Ok();
		Assert.Null(result.GetTraceId());
	}

	[Fact]
	public void GetTimestamp_Returns_Null_When_Not_Set()
	{
		var result = Result.Ok();
		Assert.Null(result.GetTimestamp());
	}

	[Fact]
	public void GetContext_Returns_Null_When_Not_Set()
	{
		var result = Result.Ok();
		Assert.Null(result.GetContext("any"));
	}

	// ============================================================
	// Context is null by default
	// ============================================================

	[Fact]
	public void Context_Is_Null_By_Default()
	{
		var result = Result.Ok("success");
		Assert.Null(result.Context);
	}

	// ============================================================
	// Fluent chaining
	// ============================================================

	[Fact]
	public void Fluent_Chaining_Works()
	{
		var result = Result.Fail("error")
			.WithTraceId("trace-1")
			.WithTimestamp()
			.WithContext("userId", 42)
			.WithContext("endpoint", "/api/users/42");

		Assert.Equal("trace-1", result.GetTraceId());
		Assert.NotNull(result.GetTimestamp());
		Assert.Equal(42, result.GetContext("userId"));
		Assert.Equal("/api/users/42", result.GetContext("endpoint"));
		Assert.False(result.Status);
		Assert.Equal("error", result.Message);
	}

	// ============================================================
	// ToResponse
	// ============================================================

	[Fact]
	public void ToResponse_Returns_Dictionary_With_Basic_Fields()
	{
		var result = Result.Ok("success");
		var response = result.ToResponse();

		Assert.True((bool)response["status"]!);
		Assert.Equal("success", response["message"]);
		Assert.Null(response["errorCode"]);
		Assert.Equal("Success", response["severity"]!.ToString());
	}

	[Fact]
	public void ToResponse_Includes_Context_When_Set()
	{
		var result = Result.Fail("error")
			.WithTraceId("trace-1")
			.WithContext("userId", 42);

		var response = result.ToResponse();

		Assert.Equal("trace-1", response["traceId"]);
		Assert.NotNull(response["context"]);
		var ctx = Assert.IsType<Dictionary<string, object>>(response["context"]);
		Assert.Equal(42, ctx["userId"]);
	}

	[Fact]
	public void ToResponse_Excludes_Context_When_Not_Set()
	{
		var result = Result.Ok();
		var response = result.ToResponse();
		Assert.False(response.ContainsKey("traceId"));
		Assert.False(response.ContainsKey("timestamp"));
		Assert.False(response.ContainsKey("context"));
	}

	// ============================================================
	// Extension on record class types (ErrorReturn, SuccessReturn, etc.)
	// ============================================================

	[Fact]
	public void WithTraceId_On_ErrorReturn_Works()
	{
		var result = Result.Fail("error").WithTraceId("t1");
		Assert.Equal("t1", result.GetTraceId());
		Assert.False(result.Status);
	}

	[Fact]
	public void WithTraceId_On_SuccessReturn_Works()
	{
		var result = Result.Ok("success").WithTraceId("t2");
		Assert.Equal("t2", result.GetTraceId());
		Assert.True(result.Status);
	}

	[Fact]
	public void WithTraceId_On_Warn_Works()
	{
		var result = Result.Warn("warning").WithTraceId("t3");
		Assert.Equal("t3", result.GetTraceId());
		Assert.True(result.Status);
	}

	[Fact]
	public void WithTraceId_On_Critical_Works()
	{
		var result = Result.Critical("critical").WithTraceId("t4");
		Assert.Equal("t4", result.GetTraceId());
		Assert.False(result.Status);
	}

	// ============================================================
	// Extension on generic IReturn<T>
	// ============================================================

	[Fact]
	public void WithTraceId_On_Generic_Return_Works()
	{
		var result = Result.Ok(42).WithTraceId("trace-gen");
		Assert.Equal("trace-gen", result.GetTraceId());
		Assert.True(result.Status);
	}

	[Fact]
	public void WithContext_On_Generic_Return_Works()
	{
		var result = Result.Ok("data").WithContext("key", "value");
		Assert.Equal("value", result.GetContext("key"));
	}

	// ============================================================
	// Struct types
	// ============================================================

	[Fact]
	public void Struct_Default_Context_Is_Null()
	{
		var s = new ErrorReturnStruct();
		Assert.Null(s.Context);
	}

	[Fact]
	public void StructT_Default_Context_Is_Null()
	{
		var s = new SuccessReturnStruct<int>();
		Assert.Null(s.Context);
	}

	[Fact]
	public void Struct_With_Context()
	{
		var ctx = new ReturnContext { TraceId = "struct-trace" };
		var s = new ErrorReturnStruct(Message: "err", Context: ctx);
		Assert.Equal("struct-trace", s.Context?.TraceId);
	}

	[Fact]
	public void StructT_With_Context()
	{
		var ctx = new ReturnContext { TraceId = "struct-t-trace" };
		var s = new SuccessReturnStruct<int>(Data: 42, Context: ctx);
		Assert.Equal("struct-t-trace", s.Context?.TraceId);
		Assert.Equal(42, s.Data);
	}

	// ============================================================
	// Severity is preserved
	// ============================================================

	[Fact]
	public void WithTraceId_Preserves_Severity()
	{
		var result = Result.Critical("critical").WithTraceId("t");
		Assert.Equal(Severity.Critical, result.Severity);
	}

	[Fact]
	public void WithContext_Preserves_Severity()
	{
		var result = Result.Warn("warning").WithContext("k", "v");
		Assert.Equal(Severity.Warning, result.Severity);
	}

	// ============================================================
	// ReturnContext internals
	// ============================================================

	[Fact]
	public void ReturnContext_Indexer_Returns_Value_When_Present()
	{
		
		var result = Result.Ok().WithContext("key1", "val1");
		Assert.Equal("val1", result.GetContext("key1"));
	}

	[Fact]
	public void ReturnContext_Indexer_Returns_Null_When_Missing()
	{
		var ctx = new ReturnContext();
		Assert.Null(ctx["nonexistent"]);
	}

	[Fact]
	public void ReturnContext_Metadata_Is_Empty_By_Default()
	{
		var ctx = new ReturnContext();
		Assert.Empty(ctx.Metadata);
	}

	[Fact]
	public void ReturnContext_TraceId_Null_By_Default()
	{
		var ctx = new ReturnContext();
		Assert.Null(ctx.TraceId);
	}

	[Fact]
	public void ReturnContext_Timestamp_Null_By_Default()
	{
		var ctx = new ReturnContext();
		Assert.Null(ctx.Timestamp);
	}

	// ============================================================
	// Multiple WithContext calls accumulate
	// ============================================================

	[Fact]
	public void Multiple_WithContext_Accumulate()
	{
		var result = Result.Ok()
			.WithContext("a", 1)
			.WithContext("b", 2)
			.WithContext("c", 3);

		Assert.Equal(1, result.GetContext("a"));
		Assert.Equal(2, result.GetContext("b"));
		Assert.Equal(3, result.GetContext("c"));
	}

	// ============================================================
	// Overwrite metadata key
	// ============================================================

	[Fact]
	public void WithContext_Overwrites_Existing_Key()
	{
		var result = Result.Ok()
			.WithContext("key", "old")
			.WithContext("key", "new");

		Assert.Equal("new", result.GetContext("key"));
	}
}
