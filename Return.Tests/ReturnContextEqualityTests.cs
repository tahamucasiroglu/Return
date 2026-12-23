using Return.Context;
using Return.Extensions;
using Return.Factory;
using Xunit;

namespace Return.Tests;

public class ReturnContextEqualityTests
{
	private static readonly DateTime Time = new(2026, 1, 2);

	private static ReturnContext Create(params (string Key, object Value)[] metadata) =>
		new() { TraceId = "t1", Timestamp = Time, Metadata = metadata.ToDictionary(m => m.Key, m => m.Value) };

	[Fact]
	public void Results_With_Equal_Context_Are_Equal()
	{
		var a = Result.Ok().WithTraceId("t1").WithTimestamp(Time).WithContext("k", 1);
		var b = Result.Ok().WithTraceId("t1").WithTimestamp(Time).WithContext("k", 1);

		Assert.Equal(a, b);
		Assert.Equal(a.GetHashCode(), b.GetHashCode());
	}

	[Fact]
	public void Metadata_Is_Compared_By_Content_Not_Order()
	{
		Assert.Equal(Create(("a", 1), ("b", 2)), Create(("b", 2), ("a", 1)));
		Assert.NotEqual(Create(("a", 1)), Create(("a", 2)));
		Assert.NotEqual(Create(("a", 1)), Create(("b", 1)));
		Assert.NotEqual(Create(("a", 1)), Create(("a", 1), ("b", 2)));
		Assert.Equal(new ReturnContext { Metadata = null! }, new ReturnContext());
	}

	[Fact]
	public void ToString_Shows_TraceId_And_Keys_But_Not_Values()
	{
		var text = Result.Ok().WithTraceId("t1").WithContext("kullanici", "gizli-deger").ToString()!;

		Assert.Contains("t1", text);
		Assert.Contains("kullanici", text);
		Assert.DoesNotContain("gizli-deger", text);
	}
}
