using Return.Abstract;
using Return.Concrete;
using Return.Extensions;
using Return.Factory;
using Xunit;

namespace Return.Tests;

public class ReturnGenericContextTests
{
	// WithTraceId tipi IReturn'e düşürünce ToResponse'un verisiz sürümü seçiliyor, "data" sessizce kayboluyordu.
	[Fact]
	public void ToResponse_After_Context_Calls_Still_Has_Data()
	{
		var response = Result.Ok(42).WithTraceId("t").WithTimestamp().WithContext("k", 1).ToResponse();

		Assert.True(response.ContainsKey("data"));
		Assert.Equal(42, response["data"]);
		Assert.Equal("t", response["traceId"]);
	}

	public static TheoryData<IReturn<int>> Sources => new()
	{
		Result.Ok(5), Result.Warn(5, "w"), Result.Fail<int>("f"), Result.Critical<int>("c")
	};

	[Theory]
	[MemberData(nameof(Sources))]
	public void Runtime_Type_And_Severity_Are_Kept(IReturn<int> source)
	{
		IReturn<int> result = source.WithTraceId("t").WithTimestamp().WithContext("k", 1);

		Assert.Equal((source.GetType(), source.Severity, source.Message, source.Data), (result.GetType(), result.Severity, result.Message, result.Data));
		Assert.Equal("t", result.GetTraceId());
		Assert.Null(source.Context);
	}

	[Fact]
	public void Non_Generic_Result_Still_Uses_The_Old_Overload()
	{
		IReturn result = Result.Fail("x").WithTraceId();

		Assert.IsType<ErrorReturn>(result);
		Assert.False(string.IsNullOrEmpty(result.GetTraceId()));
	}
}
