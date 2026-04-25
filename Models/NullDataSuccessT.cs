using System;
using Return.Concrete;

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
	/// [TR] Mesaj ve/veya exception bilgisi belirterek NullDataSuccess oluşturur.
	/// Exception verilmezse null olarak saklanır (lazy approach — gereksiz heap allocation önlenir).
	/// <para></para>
	/// [EN] Constructs a NullDataSuccess with an optional message and/or exception.
	/// If no exception is provided, it is stored as null (lazy approach — avoids unnecessary heap allocation).
	/// </summary>
	/// <param name="message">
	/// [TR] Bilgi mesajı. Varsayılan boş dizedir.
	/// <para></para>
	/// [EN] Informational message. Defaults to an empty string.
	/// </param>
	/// <param name="exception">
	/// [TR] İlgili Exception örneği. Null geçirilebilir.
	/// <para></para>
	/// [EN] The related Exception instance. Can be null.
	/// </param>
	public NullDataSuccess(
		string message = "",
		Exception? exception = null)
		: base(default, message, exception)
	{ }
}
