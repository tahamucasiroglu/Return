using Return.Pure.Abstract;
using Return.Pure.Factory;
using Xunit;

namespace Return.Pure.Tests;

public class PureReturnNullFlowTests
{
	[Fact]
	public void Data_Is_Not_Null_After_The_Check()
	{
		IReturn<string> result = Result.Ok<string>("abc");
		var record = new Return.Pure.Base.Return<string>(true, "abc", null, null);
		var total = 0;

		if (result.CheckStatusAndData) total += result.Data.Length;
		if (!result.IsDataNull) total += result.Data.Length;
		if (record.IsDataNotNull) total += record.Data.Length;

		Assert.Equal(9, total);
	}
}
