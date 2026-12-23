using Return.Abstract;
using Return.Factory;
using Xunit;

namespace Return.Tests;

public class ReturnFactoryOverloadTests
{
	[Fact]
	public void Int_ErrorCode_Overloads()
	{
		var ex = new Exception("asıl");
		var results = new IReturn[]
		{
			Result.Fail<int>(6001, "m"),
			Result.Fail(6001, "m", ex),
			Result.Fail<int>(6001, "m", ex),
			Result.Critical(6001, "m"),
			Result.Critical(6001, "m", ex),
			Result.Critical<int>(6001, "m"),
			Result.Critical<int>(6001, "m", ex)
		};

		Assert.All(results, r => Assert.Equal((6001, "m"), (r.ErrorCode, r.Message)));
		Assert.Equal(new[] { Severity.Error, Severity.Error, Severity.Error, Severity.Critical, Severity.Critical, Severity.Critical, Severity.Critical }, results.Select(r => r.Severity));
		Assert.Equal(new[] { null, ex, ex, null, ex, null, ex }, results.Select(r => r.Exception));
		Assert.Equal((Severity.Critical, 6001), (Result.Critical(6001).Severity, Result.Critical<int>(6001).ErrorCode));
	}

	// Warn'a int kodlu sürüm eklenmedi: aşağıdaki çağrıyı ele geçirir, veri sessizce hata koduna dönüşürdü.
	[Fact]
	public void Warn_With_Int_Is_Still_Data()
	{
		IReturn<int> result = Result.Warn(5, "stok az");

		Assert.Equal((5, null, "stok az"), (result.Data, result.ErrorCode, result.Message));
	}

	[Fact]
	public void Null_Message_Call_Still_Compiles()
	{
		Assert.Null(Result.Fail<string>(null).Message);
	}

	// string argümanda generic olmayan Ok kazanır; veri için tip ya da parametre adı açık yazılmalı.
	[Fact]
	public void Ok_With_String_Is_A_Message_Unless_Typed()
	{
		var message = Result.Ok("m");

		Assert.Equal("m", message.Message);
		Assert.False(message is IReturn<string>);
		Assert.Equal(("d", null), (Result.Ok<string>("d").Data, Result.Ok<string>("d").Message));
		Assert.Equal(("d", null), (Result.Ok(data: "d").Data, Result.Ok(data: "d").Message));
	}
}
