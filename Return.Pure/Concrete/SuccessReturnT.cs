using System;
using Return.Pure.Abstract;

namespace Return.Pure.Concrete;

/// <summary>
/// [TR] Başarılı durumları taşıyan, Data içeren IReturn&lt;T&gt; uygulaması.
/// <para></para>
/// [EN] IReturn&lt;T&gt; implementation that carries data for success states.
/// </summary>
/// <typeparam name="T">
/// [TR] Dönen veri tipi.
/// <para></para>
/// [EN] The type of the returned data.
/// </typeparam>
public record SuccessReturn<T> : Base.Return<T>
{
	/// <summary>
	/// [TR] Data, mesaj ve exception ile başarılı bir sonuç oluşturur.
	/// <para></para>
	/// [EN] Creates a successful result with data, message, and exception.
	/// </summary>
	/// <param name="data">
	/// [TR] Dönen veri.
	/// <para></para>
	/// [EN] The returned data.
	/// </param>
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
	public SuccessReturn(T? data, string? message, Exception? exception)
		: base(true, data, message, exception) { }

	/// <summary>
	/// [TR] Mesaj ve exception ile data içermeyen başarılı bir sonuç oluşturur.
	/// <para></para>
	/// [EN] Creates a successful result without data, with message and exception.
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
		: base(true, default, message, exception) { }

	/// <summary>
	/// [TR] Data ve exception ile başarılı bir sonuç oluşturur.
	/// <para></para>
	/// [EN] Creates a successful result with data and exception.
	/// </summary>
	/// <param name="data">
	/// [TR] Dönen veri.
	/// <para></para>
	/// [EN] The returned data.
	/// </param>
	/// <param name="exception">
	/// [TR] İsteğe bağlı exception.
	/// <para></para>
	/// [EN] Optional exception.
	/// </param>
	public SuccessReturn(T? data, Exception? exception)
		: base(true, data, null, exception) { }

	/// <summary>
	/// [TR] Data ve mesaj ile başarılı bir sonuç oluşturur.
	/// <para></para>
	/// [EN] Creates a successful result with data and message.
	/// </summary>
	/// <param name="data">
	/// [TR] Dönen veri.
	/// <para></para>
	/// [EN] The returned data.
	/// </param>
	/// <param name="message">
	/// [TR] Başarı mesajı.
	/// <para></para>
	/// [EN] Success message.
	/// </param>
	public SuccessReturn(T? data, string? message)
		: base(true, data, message, null) { }

	/// <summary>
	/// [TR] Sadece data içeren başarılı bir sonuç oluşturur.
	/// <para></para>
	/// [EN] Creates a successful result with only data.
	/// </summary>
	/// <param name="data">
	/// [TR] Dönen veri.
	/// <para></para>
	/// [EN] The returned data.
	/// </param>
	public SuccessReturn(T? data)
		: base(true, data, null, null) { }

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
		: base(true, default, null, exception) { }

	/// <summary>
	/// [TR] Varsayılan parametresiz başarılı bir sonuç oluşturur.
	/// <para></para>
	/// [EN] Creates a default parameterless successful result.
	/// </summary>
	public SuccessReturn()
		: base(true, default, null, null) { }

	/// <summary>
	/// [TR] T tipinden SuccessReturn&lt;T&gt; tipine örtük dönüşüm sağlar.
	/// <para></para>
	/// [EN] Provides implicit conversion from T to SuccessReturn&lt;T&gt;.
	/// </summary>
	/// <param name="data">
	/// [TR] Dönüştürülecek veri.
	/// <para></para>
	/// [EN] The data to convert.
	/// </param>
	public static implicit operator SuccessReturn<T>(T? data) => new(data);
}
