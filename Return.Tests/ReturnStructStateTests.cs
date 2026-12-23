using Return.Abstract;
using Return.Extensions;
using Return.Structs;
using Xunit;

namespace Return.Tests;

public class ReturnStructStateTests
{
	[Fact]
	public void Parameterless_Success_And_Warning_Structs_Have_Status_True()
	{
		var success = new SuccessReturnStruct<int>();
		var warning = new WarningReturnStruct<int>();

		Assert.Equal((true, Severity.Success), (success.Status, success.Severity));
		Assert.Equal((true, Severity.Warning), (warning.Status, warning.Severity));
	}

	public static TheoryData<IReturn> Defaults => new()
	{
		default(SuccessReturnStruct),
		default(WarningReturnStruct),
		default(SuccessReturnStruct<int>),
		default(WarningReturnStruct<int>)
	};

	// default(...) kurucu çalıştırmaz, Status false kalır. Severity de buna uymalı,
	// yoksa Match hata, Switch başarı dalını seçer.
	[Theory]
	[MemberData(nameof(Defaults))]
	public void Severity_Agrees_With_Status_On_Default_Structs(IReturn result)
	{
		Assert.False(result.Status);
		Assert.Equal(Severity.Error, result.Severity);
		Assert.Equal(
			result.Match(_ => "başarı", _ => "hata"),
			result.Switch(_ => "başarı", _ => "uyarı", _ => "hata", _ => "kritik"));
	}

	public static TheoryData<IReturn> AllStructs => new()
	{
		new SuccessReturnStruct("m", null),
		new WarningReturnStruct("m", null),
		new ErrorReturnStruct("m"),
		new CriticalReturnStruct("m"),
		new SuccessReturnStruct<int>(5, "m"),
		new WarningReturnStruct<int>(5, "m"),
		new ErrorReturnStruct<int>(5, "m"),
		new CriticalReturnStruct<int>(5, "m")
	};

	[Theory]
	[MemberData(nameof(AllStructs))]
	public void Context_Is_Applied_To_Every_Struct(IReturn source)
	{
		var result = source.WithTraceId("t1").WithContext("k", 1).WithTimestamp(new DateTime(2026, 1, 2));

		Assert.Equal(("t1", (object?)1, new DateTime(2026, 1, 2)), (result.GetTraceId(), result.GetContext("k"), result.GetTimestamp()));
		Assert.Equal((source.GetType(), source.Status, source.Severity, "m"), (result.GetType(), result.Status, result.Severity, result.Message));
		if (source is IReturn<int>)
			Assert.Equal(5, Assert.IsAssignableFrom<IReturn<int>>(result).Data);
	}
}
