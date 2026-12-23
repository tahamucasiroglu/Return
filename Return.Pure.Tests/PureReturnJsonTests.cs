using System.Text.Json;
using Return.Pure.Abstract;
using Return.Pure.Concrete;
using Return.Pure.Factory;
using Xunit;

namespace Return.Pure.Tests;

public class PureReturnJsonTests
{
	[Fact]
	public void Result_With_Thrown_Exception_Is_Serializable()
	{
		Exception thrown;
		try { throw new InvalidOperationException("gizli"); }
		catch (Exception ex) { thrown = ex; }

		foreach (IReturn result in new[] { Result.Fail("m", thrown), Result.Fail<int>("m", thrown) })
		{
			foreach (var json in new[] { JsonSerializer.Serialize(result, result.GetType()), JsonSerializer.Serialize(result) })
			{
				Assert.Contains("\"Message\":\"m\"", json);
				Assert.DoesNotContain("gizli", json);
			}
		}
	}

	[Fact]
	public void Success_Result_Round_Trips()
	{
		var result = JsonSerializer.Deserialize<SuccessReturn<int>>(JsonSerializer.Serialize(new SuccessReturn<int>(42)))!;

		Assert.Equal((true, 42), (result.Status, result.Data));
	}
}
