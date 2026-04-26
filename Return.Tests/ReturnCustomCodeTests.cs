#pragma warning disable CS1591
using System.Collections.Generic;
using System.Globalization;
using Return.Factory;
using Return.Localization;
using Xunit;

namespace Return.Tests;

public class ReturnCustomCodeTests : IDisposable
{
	public ReturnCustomCodeTests()
	{
		ReturnLocalization.ClearOverrides();
		ReturnLocalization.CustomResolver = null;
	}

	public void Dispose()
	{
		ReturnLocalization.ClearOverrides();
		ReturnLocalization.CustomResolver = null;
	}

	// ============================================================
	// RegisterMessage — Single Code
	// ============================================================

	[Fact]
	public void RegisterMessage_Resolves_On_Fail()
	{
		ReturnLocalization.RegisterMessage(7001, "Payment gateway timeout");

		var result = Result.Fail(7001);
		Assert.False(result.Status);
		Assert.Equal(7001, result.ErrorCode);
		Assert.Equal("Payment gateway timeout", result.Message);
	}

	[Fact]
	public void RegisterMessage_TR_Culture()
	{
		ReturnLocalization.RegisterMessage(7001, "Ödeme zaman aşımı", "tr");

		var msg = ReturnLocalization.Resolve(7001, "tr");
		Assert.Equal("Ödeme zaman aşımı", msg);
	}

	[Fact]
	public void RegisterMessage_EN_Culture()
	{
		ReturnLocalization.RegisterMessage(7002, "Insufficient funds", "en");

		var msg = ReturnLocalization.Resolve(7002, "en");
		Assert.Equal("Insufficient funds", msg);
	}

	// ============================================================
	// RegisterMessages — Multiple Codes (single culture)
	// ============================================================

	[Fact]
	public void RegisterMessages_Bulk_Registration()
	{
		ReturnLocalization.RegisterMessages(new Dictionary<int, string>
		{
			[7001] = "Payment timeout",
			[7002] = "Insufficient funds",
			[7003] = "Card declined"
		}, "en");

		Assert.Equal("Payment timeout", ReturnLocalization.Resolve(7001, "en"));
		Assert.Equal("Insufficient funds", ReturnLocalization.Resolve(7002, "en"));
		Assert.Equal("Card declined", ReturnLocalization.Resolve(7003, "en"));
	}

	// ============================================================
	// Register — EN/TR pairs
	// ============================================================

	[Fact]
	public void Register_EN_TR_Pairs()
	{
		ReturnLocalization.Register(new Dictionary<int, (string en, string tr)>
		{
			[8001] = ("Server busy", "Sunucu meşgul"),
			[8002] = ("Rate limit exceeded", "Rate limit aşıldı")
		});

		Assert.Equal("Server busy", ReturnLocalization.Resolve(8001, "en"));
		Assert.Equal("Sunucu meşgul", ReturnLocalization.Resolve(8001, "tr"));
		Assert.Equal("Rate limit exceeded", ReturnLocalization.Resolve(8002, "en"));
		Assert.Equal("Rate limit aşıldı", ReturnLocalization.Resolve(8002, "tr"));
	}

	// ============================================================
	// CustomResolver — Func override
	// ============================================================

	[Fact]
	public void CustomResolver_Takes_Priority()
	{
		ReturnLocalization.RegisterMessage(7001, "Registered message");
		ReturnLocalization.CustomResolver = code => $"Custom: {code}";

		var msg = ReturnLocalization.Resolve(7001);
		Assert.Equal("Custom: 7001", msg);
	}

	// ============================================================
	// ClearOverrides
	// ============================================================

	[Fact]
	public void ClearOverrides_Removes_All()
	{
		ReturnLocalization.RegisterMessage(7001, "Test message");
		ReturnLocalization.ClearOverrides();

		var msg = ReturnLocalization.Resolve(7001, "en");
		Assert.Null(msg);
	}

	// ============================================================
	// Fail(int) overload
	// ============================================================

	[Fact]
	public void Fail_Int_WithErrorCode_Sets_Code()
	{
		ReturnLocalization.RegisterMessage(9001, "Custom error 9001");

		var result = Result.Fail(9001);
		Assert.False(result.Status);
		Assert.Equal(9001, result.ErrorCode);
		Assert.Equal("Custom error 9001", result.Message);
	}

	[Fact]
	public void Fail_Int_Explicit_Message_Overrides()
	{
		ReturnLocalization.RegisterMessage(9001, "Registered msg", "en");

		var result = Result.Fail(9001, "Override message");
		Assert.Equal("Override message", result.Message);
	}
}
