using System.Text.Json;
using Return.Abstract;
using Return.Concrete;
using Return.Factory;
using Return.Structs;
using Xunit;

namespace Return.Tests;

public class ReturnJsonTests
{
	private static readonly Exception Thrown = Catch();

	private static Exception Catch()
	{
		try { throw new InvalidOperationException("gizli"); }
		catch (Exception ex) { return ex; }
	}

	public static TheoryData<IReturn> Results => new()
	{
		Result.Try(() => throw new InvalidOperationException("gizli")),
		Result.Try<int>(() => throw new InvalidOperationException("gizli")),
		new CriticalReturn<int>("m", Thrown),
		new SuccessReturnStruct("m", Thrown),
		new WarningReturnStruct("m", Thrown),
		new ErrorReturnStruct("m", Thrown),
		new CriticalReturnStruct("m", Thrown),
		new SuccessReturnStruct<int>(1, "m", Thrown),
		new WarningReturnStruct<int>(1, "m", Thrown),
		new ErrorReturnStruct<int>(1, "m", Thrown),
		new CriticalReturnStruct<int>(1, "m", Thrown)
	};

	// Fırlatılmış istisnanın TargetSite özelliği System.Text.Json'da NotSupportedException verir.
	[Theory]
	[MemberData(nameof(Results))]
	public void Result_With_Thrown_Exception_Is_Serializable_And_Does_Not_Leak(IReturn result)
	{
		foreach (var json in new[] { JsonSerializer.Serialize(result, result.GetType()), JsonSerializer.Serialize(result) })
		{
			using var document = JsonDocument.Parse(json);
			Assert.False(document.RootElement.TryGetProperty("Exception", out _), json);
			Assert.True(document.RootElement.TryGetProperty("Status", out _), json);
			Assert.DoesNotContain("StackTrace", json);
		}
	}

	[Fact]
	public void Success_Result_Round_Trips()
	{
		var json = JsonSerializer.Serialize(new SuccessReturn<int>(42, "m"));

		var result = JsonSerializer.Deserialize<SuccessReturn<int>>(json)!;

		Assert.Equal((true, 42, "m"), (result.Status, result.Data, result.Message));
	}
}
