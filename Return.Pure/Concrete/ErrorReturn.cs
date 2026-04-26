using System;
using Return.Pure.Abstract;

namespace Return.Pure.Concrete;

/// <summary>
/// [TR] Hatalı durumları temsil eden sealed record. Status her zaman false.
/// <para></para>
/// [EN] Sealed record representing error states. Status is always false.
/// </summary>
public sealed record ErrorReturn : Base.Return
{
	/// <summary>
	/// [TR] Hata mesajı ve exception ile hatalı bir sonuç oluşturur.
	/// <para></para>
	/// [EN] Creates an error result with a message and exception.
	/// </summary>
	/// <param name="message">
	/// [TR] Hata mesajı.
	/// <para></para>
	/// [EN] Error message.
	/// </param>
	/// <param name="exception">
	/// [TR] İsteğe bağlı exception.
	/// <para></para>
	/// [EN] Optional exception.
	/// </param>
	public ErrorReturn(string? message, Exception? exception)
		: base(false, message, exception) { }

	/// <summary>
	/// [TR] Sadece hata mesajı içeren bir sonuç oluşturur.
	/// <para></para>
	/// [EN] Creates an error result with only a message.
	/// </summary>
	/// <param name="message">
	/// [TR] Hata mesajı.
	/// <para></para>
	/// [EN] Error message.
	/// </param>
	public ErrorReturn(string? message)
		: base(false, message, null) { }

	/// <summary>
	/// [TR] Sadece exception içeren hatalı bir sonuç oluşturur.
	/// <para></para>
	/// [EN] Creates an error result with only an exception.
	/// </summary>
	/// <param name="exception">
	/// [TR] İsteğe bağlı exception.
	/// <para></para>
	/// [EN] Optional exception.
	/// </param>
	public ErrorReturn(Exception? exception)
		: base(false, null, exception) { }

	/// <summary>
	/// [TR] Varsayılan parametresiz hatalı bir sonuç oluşturur.
	/// <para></para>
	/// [EN] Creates a default parameterless error result.
	/// </summary>
	public ErrorReturn()
		: base(false, null, null) { }
}
