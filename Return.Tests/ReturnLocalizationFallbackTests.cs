using System.Globalization;
using Return.Factory;
using Return.Localization;
using Xunit;

namespace Return.Tests;

public class ReturnLocalizationFallbackTests : IDisposable
{
	private readonly CultureInfo _culture = CultureInfo.CurrentUICulture;

	public ReturnLocalizationFallbackTests() => Reset();

	public void Dispose()
	{
		CultureInfo.CurrentUICulture = _culture;
		Reset();
	}

	private static void Reset()
	{
		ReturnLocalization.ClearOverrides();
		ReturnLocalization.CustomResolver = null;
		ReturnLocalization.Language = ReturnLanguage.Auto;
	}

	private static void RegisterPayment() =>
		ReturnLocalization.Register(new Dictionary<int, (string en, string tr)> { [6001] = ("Payment failed", "Ödeme başarısız") });

	// InvariantGlobalization açıkken (resmî Alpine imajları) kültür nesnesi kurulamaz.
	// Geçersiz kültür adı aynı yolu bu süreçte tetikler.
	[Fact]
	public void Unusable_Culture_Falls_Back_To_English_Resource()
	{
		Assert.Equal("Resource not found", ReturnLocalization.Resolve(1001, "!!"));
		Assert.Null(ReturnLocalization.Resolve(99999, "!!"));
	}

	[Theory]
	[InlineData("de")]
	[InlineData("iv")]
	[InlineData("de-DE")]
	public void Registered_Message_Falls_Back_To_English(string culture)
	{
		RegisterPayment();

		Assert.Equal("Payment failed", ReturnLocalization.Resolve(6001, culture));
	}

	[Fact]
	public void Registered_Message_Falls_Back_On_The_Fail_Path()
	{
		RegisterPayment();
		CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;

		Assert.Equal("Payment failed", Result.Fail(6001).Message);
	}

	[Fact]
	public void English_Registration_Wins_Over_Neutral_Resource_But_Not_Over_Turkish_Resource()
	{
		ReturnLocalization.RegisterMessage(1001, "Özel EN", "en");
		ReturnLocalization.RegisterMessage(7001, "x", "en");

		Assert.Equal("Özel EN", ReturnLocalization.Resolve(1001, "de"));
		Assert.Equal("Kaynak bulunamadı", ReturnLocalization.Resolve(1001, "tr"));
		Assert.Equal("x", ReturnLocalization.Resolve(7001, "tr"));
	}

	[Fact]
	public void Turkish_Registration_Does_Not_Leak_Into_English()
	{
		ReturnLocalization.RegisterMessage(7001, "yalnız tr", "tr");

		Assert.Null(ReturnLocalization.Resolve(7001, "en"));
	}

	[Fact]
	public void Message_Registered_Without_Culture_Is_Found_In_Any_Language()
	{
		CultureInfo.CurrentUICulture = new CultureInfo("en");
		ReturnLocalization.RegisterMessage(7001, "m");
		ReturnLocalization.Language = ReturnLanguage.Turkish;

		Assert.Equal("m", Result.Fail(7001).Message);
	}

	[Fact]
	public void Regional_Registration_Is_Found_And_Can_Be_Updated()
	{
		ReturnLocalization.Language = ReturnLanguage.Turkish;

		ReturnLocalization.RegisterMessage(7001, "A", "tr-TR");
		Assert.Equal("A", Result.Fail(7001).Message);

		ReturnLocalization.RegisterMessage(7001, "B", "tr-TR");
		Assert.Equal("B", Result.Fail(7001).Message);

		ReturnLocalization.RegisterMessage(7001, "C", "tr");
		Assert.Equal("C", Result.Fail(7001).Message);
		Assert.Equal("B", ReturnLocalization.Resolve(7001, "tr-TR"));
	}

	[Fact]
	public void Culture_Name_Is_Case_Insensitive()
	{
		ReturnLocalization.RegisterMessage(7002, "X", "TR");

		Assert.Equal("X", ReturnLocalization.Resolve(7002, "tr"));
	}

	[Fact]
	public void Regional_Lookup_Finds_Parent_Registration()
	{
		ReturnLocalization.RegisterMessage(1001, "Özel", "tr");

		Assert.Equal("Özel", ReturnLocalization.Resolve(1001, "tr-TR"));
	}
}
