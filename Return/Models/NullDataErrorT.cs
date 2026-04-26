using System;
using Return.Abstract;
using Return.Concrete;
using Return.Hooks;

namespace Return.Models;

/// <summary>
/// [TR] Veri dönmesi gerekirken veri gelmedi. Hata statüsünde NullData senaryosu.
/// Exception sadece geçirildiğinde saklanır, otomatik oluşturulmaz (lazy approach).
/// <para></para>
/// [EN] Scenario where data was expected but none was returned. Represents a null-data error state.
/// Exception is stored only when explicitly provided, not auto-created (lazy approach).
/// </summary>
/// <typeparam name="T">
/// [TR] İlgili Data tipi.
/// <para></para>
/// [EN] The type of the data.
/// </typeparam>
public sealed record NullDataError<T> : ErrorReturn<T>
{
	/// <summary>
	/// [TR] Sonucun önem seviyesi. Her zaman Error.
	/// <para></para>
	/// [EN] Severity of the result. Always Error.
	/// </summary>
	public override Severity Severity => Severity.Error;

	/// <summary>
	/// [TR] Mesaj ve/veya exception bilgisi belirterek NullDataError oluşturur.
	/// <para></para>
	/// [EN] Constructs a NullDataError with an optional message and/or exception.
	/// </summary>
	public NullDataError(
		string message = "",
		Exception? exception = null)
		: base(default, message, exception)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Mevcut bir IReturn nesnesinden mesaj ve exception bilgisi alarak NullDataError oluşturur.
	/// <para></para>
	/// [EN] Constructs a NullDataError using message and exception information from an existing IReturn instance.
	/// </summary>
	public NullDataError(IReturn ret)
		: base(ret.Message, ret.Exception)
	{ ReturnHooks.NotifyCreated(this); }
}
