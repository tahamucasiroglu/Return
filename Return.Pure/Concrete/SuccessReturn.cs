using System;
using Return.Pure.Abstract;

namespace Return.Pure.Concrete;

/// <summary>
/// [TR] Başarılı durumları temsil eden sealed record. Status her zaman true.
/// <para></para>
/// [EN] Sealed record representing success states. Status is always true.
/// </summary>
public sealed record SuccessReturn : Base.Return
{
	/// <summary>
	/// [TR] Mesaj ve exception ile başarılı bir sonuç oluşturur.
	/// <para></para>
	/// [EN] Creates a successful result with a message and exception.
	/// </summary>
	/// <param name="message">
	/// [TR] Başarı mesajı.
	/// <para></para>
	/// [EN] Success message.
	/// </param>
	/// <param name="exception">
	/// [TR] İsteğe bağlı exception.
	/// <para></para>
	/// [EN] Optional exception.
	/// </param>
	public SuccessReturn(string? message, Exception? exception)
		: base(true, message, exception) { }

	/// <summary>
	/// [TR] Sadece mesaj içeren başarılı bir sonuç oluşturur.
	/// <para></para>
	/// [EN] Creates a successful result with only a message.
	/// </summary>
	/// <param name="message">
	/// [TR] Başarı mesajı.
	/// <para></para>
	/// [EN] Success message.
	/// </param>
	public SuccessReturn(string? message)
		: base(true, message, null) { }

	/// <summary>
	/// [TR] Sadece exception içeren başarılı bir sonuç oluşturur.
	/// <para></para>
	/// [EN] Creates a successful result with only an exception.
	/// </summary>
	/// <param name="exception">
	/// [TR] İsteğe bağlı exception.
	/// <para></para>
	/// [EN] Optional exception.
	/// </param>
	public SuccessReturn(Exception? exception)
		: base(true, null, exception) { }

	/// <summary>
	/// [TR] Varsayılan parametresiz başarılı bir sonuç oluşturur.
	/// <para></para>
	/// [EN] Creates a default parameterless successful result.
	/// </summary>
	public SuccessReturn()
		: base(true, null, null) { }
}
