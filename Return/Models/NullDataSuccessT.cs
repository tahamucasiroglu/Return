using System;
using Return.Abstract;
using Return.Concrete;
using Return.Hooks;

namespace Return.Models;

/// <summary>
/// [TR] Filtre sonucu "hata değil, fakat veri null" durumu.
/// Hata olarak değil, "Data boş ama hata değil" senaryosu.
/// Exception sadece geçirildiğinde saklanır, otomatik oluşturulmaz (lazy approach).
/// <para></para>
/// [EN] Scenario where the filter did not produce an error, but the data is null.
/// Not an error per se, but "Data is empty yet not an error" scenario.
/// Exception is stored only when explicitly provided, not auto-created (lazy approach).
/// </summary>
/// <typeparam name="T">
/// [TR] İlgili Data tipi.
/// <para></para>
/// [EN] The type of the data.
/// </typeparam>
public sealed record NullDataSuccess<T> : SuccessReturn<T>
{
	/// <summary>
	/// [TR] Sonucun önem seviyesi. Her zaman Warning (veri null ama hata değil).
	/// <para></para>
	/// [EN] Severity of the result. Always Warning (data is null but not an error).
	/// </summary>
	public override Severity Severity => Severity.Warning;

	/// <summary>
	/// [TR] Mesaj ve/veya exception bilgisi belirterek NullDataSuccess oluşturur.
	/// <para></para>
	/// [EN] Constructs a NullDataSuccess with an optional message and/or exception.
	/// </summary>
	public NullDataSuccess(
		string message = "",
		Exception? exception = null)
		: base(default, message, exception)
	{ ReturnHooks.NotifyCreated(this); }
}
