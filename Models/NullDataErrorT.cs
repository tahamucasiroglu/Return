using System;
using Return.Abstract;
using Return.Concrete;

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
	/// [TR] Mesaj ve/veya exception bilgisi belirterek NullDataError oluşturur.
	/// Exception verilmezse null olarak saklanır (lazy approach — gereksiz heap allocation önlenir).
	/// <para></para>
	/// [EN] Constructs a NullDataError with an optional message and/or exception.
	/// If no exception is provided, it is stored as null (lazy approach — avoids unnecessary heap allocation).
	/// </summary>
	/// <param name="message">
	/// [TR] Hata mesajı. Varsayılan boş dizedir.
	/// <para></para>
	/// [EN] Error message. Defaults to an empty string.
	/// </param>
	/// <param name="exception">
	/// [TR] İlgili Exception örneği. Null geçirilebilir.
	/// <para></para>
	/// [EN] The related Exception instance. Can be null.
	/// </param>
	public NullDataError(
		string message = "",
		Exception? exception = null)
		: base(default, message, exception)
	{ }

	/// <summary>
	/// [TR] Mevcut bir IReturn nesnesinden mesaj ve exception bilgisi alarak NullDataError oluşturur.
	/// <para></para>
	/// [EN] Constructs a NullDataError using message and exception information from an existing IReturn instance.
	/// </summary>
	/// <param name="ret">
	/// [TR] Hata bilgilerini içeren IReturn nesnesi.
	/// <para></para>
	/// [EN] The IReturn instance containing error information.
	/// </param>
	public NullDataError(IReturn ret)
		: base(ret.Message, ret.Exception)
	{ }
}
