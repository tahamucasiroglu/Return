using System.Globalization;
using Return.Abstract;
using Return.Localization;
using Xunit;

namespace Return.Tests;

public class ReturnLocalizationTests
{
	[Fact]
	public void Resolve_ReturnsEnglish_ForDefaultCulture()
	{
		var origCulture = CultureInfo.CurrentUICulture;
		try
		{
			CultureInfo.CurrentUICulture = new CultureInfo("en");
			ReturnLocalization.ClearOverrides();
			ReturnLocalization.CustomResolver = null;

			var msg = ReturnLocalization.Resolve(1001);
			Assert.Equal("Resource not found", msg);
		}
		finally
		{
			CultureInfo.CurrentUICulture = origCulture;
		}
	}

	[Fact]
	public void Resolve_ReturnsTurkish_ForTurkishCulture()
	{
		var origCulture = CultureInfo.CurrentUICulture;
		try
		{
			CultureInfo.CurrentUICulture = new CultureInfo("tr");
			ReturnLocalization.ClearOverrides();
			ReturnLocalization.CustomResolver = null;

			var msg = ReturnLocalization.Resolve(1001);
			Assert.Equal("Kaynak bulunamadı", msg);
		}
		finally
		{
			CultureInfo.CurrentUICulture = origCulture;
		}
	}

	[Fact]
	public void Resolve_ReturnsNull_ForUnknownCode()
	{
		ReturnLocalization.ClearOverrides();
		ReturnLocalization.CustomResolver = null;

		var msg = ReturnLocalization.Resolve(99999);
		Assert.Null(msg);
	}

	[Fact]
	public void RegisterMessage_OverridesResource()
	{
		var origCulture = CultureInfo.CurrentUICulture;
		try
		{
			CultureInfo.CurrentUICulture = new CultureInfo("en");
			ReturnLocalization.ClearOverrides();
			ReturnLocalization.CustomResolver = null;

			ReturnLocalization.RegisterMessage(1001, "Custom not found", "en");
			var msg = ReturnLocalization.Resolve(1001, "en");
			Assert.Equal("Custom not found", msg);
		}
		finally
		{
			CultureInfo.CurrentUICulture = origCulture;
			ReturnLocalization.ClearOverrides();
		}
	}

	[Fact]
	public void ClearOverrides_FallsBackToResource()
	{
		var origCulture = CultureInfo.CurrentUICulture;
		try
		{
			CultureInfo.CurrentUICulture = new CultureInfo("en");
			ReturnLocalization.CustomResolver = null;

			ReturnLocalization.RegisterMessage(1001, "override", "en");
			ReturnLocalization.ClearOverrides();

			var msg = ReturnLocalization.Resolve(1001, "en");
			Assert.Equal("Resource not found", msg);
		}
		finally
		{
			CultureInfo.CurrentUICulture = origCulture;
		}
	}

	[Fact]
	public void CustomResolver_WinsOverAll()
	{
		ReturnLocalization.ClearOverrides();
		ReturnLocalization.RegisterMessage(1001, "registered", "en");
		ReturnLocalization.CustomResolver = code => code == 1001 ? "custom resolver" : null;

		var msg = ReturnLocalization.Resolve(1001, "en");
		Assert.Equal("custom resolver", msg);

		ReturnLocalization.CustomResolver = null;
	}

	[Fact]
	public void RegisterMessages_BatchRegisters()
	{
		ReturnLocalization.ClearOverrides();
		ReturnLocalization.CustomResolver = null;

		ReturnLocalization.RegisterMessages(new Dictionary<int, string>
		{
			[8001] = "Custom error 1",
			[8002] = "Custom error 2"
		}, "en");

		Assert.Equal("Custom error 1", ReturnLocalization.Resolve(8001, "en"));
		Assert.Equal("Custom error 2", ReturnLocalization.Resolve(8002, "en"));

		ReturnLocalization.ClearOverrides();
	}

	[Fact]
	public void SpecificCulture_OnlyOverridesThatCulture()
	{
		ReturnLocalization.ClearOverrides();
		ReturnLocalization.CustomResolver = null;

		ReturnLocalization.RegisterMessage(1001, "Sadece TR override", "tr");

		Assert.Equal("Sadece TR override", ReturnLocalization.Resolve(1001, "tr"));
		Assert.Equal("Resource not found", ReturnLocalization.Resolve(1001, "en"));

		ReturnLocalization.ClearOverrides();
	}
}
