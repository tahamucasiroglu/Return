using Return.Abstract;
using Return.Factory;
using Return.Structs;
using Xunit;

namespace Return.Tests;

/// <summary>Kontrolden sonra Data'nın null sayılmadığını sınar; asıl denetim bu dosyanın derlenmesidir.</summary>
public class ReturnNullFlowTests
{
	private static int Length(string value) => value.Length;

	[Fact]
	public void Data_Is_Not_Null_After_The_Check()
	{
		IReturn<string> result = Result.Ok<string>("abc");
		var record = new Return.Base.Return<string>(true, "abc", null, null);
		var value = new SuccessReturnStruct<string>("abc");
		var total = 0;

		if (result.CheckStatusAndData) total += Length(result.Data);
		if (result.IsDataNotNull) total += Length(result.Data);
		if (!result.IsDataNull) total += result.Data.Length;
		if (record.CheckStatusAndData) total += Length(record.Data);
		if (value.CheckStatusAndData) total += Length(value.Data);

		Assert.Equal(15, total);
	}
}
