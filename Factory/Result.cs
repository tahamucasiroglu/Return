using System;
using Return.Abstract;
using Return.Concrete;

namespace Return.Factory;

/// <summary>
/// [TR] Return kütüphanesi için statik fabrika metotları.
/// <c>Result.Ok()</c>, <c>Result.Fail()</c> gibi kısa yollarla IReturn oluşturmayı sağlar.
/// <para></para>
/// [EN] Static factory methods for the Return library.
/// Provides shortcuts like <c>Result.Ok()</c>, <c>Result.Fail()</c> to create IReturn instances.
/// </summary>
public static class Result
{
	/// <summary>
	/// [TR] Başarılı, data içermeyen bir sonuç döner.
	/// <para></para>
	/// [EN] Returns a successful result without data.
	/// </summary>
	public static IReturn Ok() => new SuccessReturn();

	/// <summary>
	/// [TR] Mesaj içeren başarılı bir sonuç döner.
	/// <para></para>
	/// [EN] Returns a successful result with a message.
	/// </summary>
	/// <param name="message">
	/// [TR] Bilgi mesajı.
	/// <para></para>
	/// [EN] Informational message.
	/// </param>
	public static IReturn Ok(string? message) => new SuccessReturn(message);

	/// <summary>
	/// [TR] Data taşıyan başarılı bir sonuç döner.
	/// <para></para>
	/// [EN] Returns a successful result carrying data.
	/// </summary>
	/// <typeparam name="T">
	/// [TR] Data tipi.
	/// <para></para>
	/// [EN] The type of the data.
	/// </typeparam>
	/// <param name="data">
	/// [TR] Taşınacak veri.
	/// <para></para>
	/// [EN] The data to carry.
	/// </param>
	public static IReturn<T> Ok<T>(T? data) => new SuccessReturn<T>(data);

	/// <summary>
	/// [TR] Data ve mesaj taşıyan başarılı bir sonuç döner.
	/// <para></para>
	/// [EN] Returns a successful result carrying data and a message.
	/// </summary>
	/// <typeparam name="T">
	/// [TR] Data tipi.
	/// <para></para>
	/// [EN] The type of the data.
	/// </typeparam>
	/// <param name="data">
	/// [TR] Taşınacak veri.
	/// <para></para>
	/// [EN] The data to carry.
	/// </param>
	/// <param name="message">
	/// [TR] Bilgi mesajı.
	/// <para></para>
	/// [EN] Informational message.
	/// </param>
	public static IReturn<T> Ok<T>(T? data, string? message) => new SuccessReturn<T>(data, message);

	/// <summary>
	/// [TR] Hata mesajı içeren bir sonuç döner.
	/// <para></para>
	/// [EN] Returns an error result with a message.
	/// </summary>
	/// <param name="message">
	/// [TR] Hata mesajı.
	/// <para></para>
	/// [EN] Error message.
	/// </param>
	public static IReturn Fail(string? message) => new ErrorReturn(message);

	/// <summary>
	/// [TR] Exception içeren bir sonuç döner.
	/// <para></para>
	/// [EN] Returns an error result with an exception.
	/// </summary>
	/// <param name="exception">
	/// [TR] İlgili Exception.
	/// <para></para>
	/// [EN] The related Exception.
	/// </param>
	public static IReturn Fail(Exception? exception) => new ErrorReturn(exception);

	/// <summary>
	/// [TR] Hata mesajı ve exception içeren bir sonuç döner.
	/// <para></para>
	/// [EN] Returns an error result with a message and exception.
	/// </summary>
	/// <param name="message">
	/// [TR] Hata mesajı.
	/// <para></para>
	/// [EN] Error message.
	/// </param>
	/// <param name="exception">
	/// [TR] İlgili Exception.
	/// <para></para>
	/// [EN] The related Exception.
	/// </param>
	public static IReturn Fail(string? message, Exception? exception) => new ErrorReturn(message, exception);

	/// <summary>
	/// [TR] Hata mesajı içeren, data tipi belirtilmiş bir sonuç döner.
	/// <para></para>
	/// [EN] Returns a typed error result with a message.
	/// </summary>
	/// <typeparam name="T">
	/// [TR] Data tipi.
	/// <para></para>
	/// [EN] The type of the data.
	/// </typeparam>
	/// <param name="message">
	/// [TR] Hata mesajı.
	/// <para></para>
	/// [EN] Error message.
	/// </param>
	public static IReturn<T> Fail<T>(string? message) => new ErrorReturn<T>(message);

	/// <summary>
	/// [TR] Hata mesajı ve exception içeren, data tipi belirtilmiş bir sonuç döner.
	/// <para></para>
	/// [EN] Returns a typed error result with a message and exception.
	/// </summary>
	/// <typeparam name="T">
	/// [TR] Data tipi.
	/// <para></para>
	/// [EN] The type of the data.
	/// </typeparam>
	/// <param name="message">
	/// [TR] Hata mesajı.
	/// <para></para>
	/// [EN] Error message.
	/// </param>
	/// <param name="exception">
	/// [TR] İlgili Exception.
	/// <para></para>
	/// [EN] The related Exception.
	/// </param>
	public static IReturn<T> Fail<T>(string? message, Exception? exception) => new ErrorReturn<T>(message, exception);
}
