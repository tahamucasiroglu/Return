using System;
using Return.Pure.Abstract;

namespace Return.Pure.Concrete;

/// <summary>
/// [TR] Hata içeren, Data taşıyan IReturn&lt;T&gt; uygulaması. Status her zaman false.
/// <para></para>
/// [EN] IReturn&lt;T&gt; implementation that carries data with an error. Status is always false.
/// </summary>
/// <typeparam name="T">
/// [TR] Dönen veri tipi.
/// <para></para>
/// [EN] The type of the returned data.
/// </typeparam>
public record ErrorReturn<T> : Base.Return<T>
{
	/// <summary>
	/// [TR] Data, hata mesajı ve exception ile hatalı bir sonuç oluşturur.
	/// <para></para>
	/// [EN] Creates an error result with data, message, and exception.
	/// </summary>
	/// <param name="data">
	/// [TR] Dönen veri.
	/// <para></para>
	/// [EN] The returned data.
	/// </param>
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
	public ErrorReturn(T? data, string? message, Exception? exception)
		: base(false, data, message, exception) { }

	/// <summary>
	/// [TR] Hata mesajı ve exception ile data içermeyen hatalı bir sonuç oluşturur.
	/// <para></para>
	/// [EN] Creates an error result without data, with message and exception.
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
		: base(false, default, message, exception) { }

	/// <summary>
	/// [TR] Data ve exception ile hatalı bir sonuç oluşturur.
	/// <para></para>
	/// [EN] Creates an error result with data and exception.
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
	public ErrorReturn(T? data, Exception? exception)
		: base(false, data, null, exception) { }

	/// <summary>
	/// [TR] Data ve hata mesajı ile hatalı bir sonuç oluşturur.
	/// <para></para>
	/// [EN] Creates an error result with data and message.
	/// </summary>
	/// <param name="data">
	/// [TR] Dönen veri.
	/// <para></para>
	/// [EN] The returned data.
	/// </param>
	/// <param name="message">
	/// [TR] Hata mesajı.
	/// <para></para>
	/// [EN] Error message.
	/// </param>
	public ErrorReturn(T? data, string? message)
		: base(false, data, message, null) { }

	/// <summary>
	/// [TR] Sadece data içeren hatalı bir sonuç oluşturur.
	/// <para></para>
	/// [EN] Creates an error result with only data.
	/// </summary>
	/// <param name="data">
	/// [TR] Dönen veri.
	/// <para></para>
	/// [EN] The returned data.
	/// </param>
	public ErrorReturn(T? data)
		: base(false, data, null, null) { }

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
		: base(false, default, null, exception) { }

	/// <summary>
	/// [TR] Varsayılan parametresiz hatalı bir sonuç oluşturur.
	/// <para></para>
	/// [EN] Creates a default parameterless error result.
	/// </summary>
	public ErrorReturn()
		: base(false, default, null, null) { }
}
