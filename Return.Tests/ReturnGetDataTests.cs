using Return.Abstract;
using Return.Concrete;
using Return.Extensions;
using Return.Factory;
using Xunit;

namespace Return.Tests;

public class ReturnGetDataTests
{
	// Değer tiplerinde "Data is null" hep false olduğu için varsayılana hiç düşülmüyordu.
	[Fact]
	public async Task GetDataOrDefault_Returns_Default_For_Failed_Value_Types()
	{
		var id = Guid.NewGuid();

		Assert.Equal(-1, Result.Fail<int>("x").GetDataOrDefault(-1));
		Assert.Equal(id, Result.Fail<Guid>("x").GetDataOrDefault(id));
		Assert.Equal(-1, await Task.FromResult(Result.Fail<int>("x")).GetDataOrDefaultAsync(-1));
	}

	[Fact]
	public async Task GetDataOrDefault_Keeps_Real_Data()
	{
		IReturn<int> partial = new ErrorReturn<int>(5, "kısmi");

		Assert.Equal(0, Result.Ok(0).GetDataOrDefault(-1));
		Assert.Equal(5, partial.GetDataOrDefault(-1));
		Assert.Equal(0, await Task.FromResult(Result.Ok(0)).GetDataOrDefaultAsync(-1));
		Assert.Equal(5, await Task.FromResult(partial).GetDataOrDefaultAsync(-1));
	}
}
