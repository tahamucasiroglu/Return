using System;
using Return.Pure.Abstract;
using Return.Pure.Concrete;

namespace Return.Pure.Factory;

/// <summary>
/// [TR] Return.Pure için statik fabrika metotları.
/// <para></para>
/// [EN] Static factory methods for Return.Pure.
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
	public static IReturn Ok(string? message) => new SuccessReturn(message);

	/// <summary>
	/// [TR] Data taşıyan başarılı bir sonuç döner.
	/// <para></para>
	/// [EN] Returns a successful result carrying data.
	/// </summary>
	public static IReturn<T> Ok<T>(T? data) => new SuccessReturn<T>(data);

	/// <summary>
	/// [TR] Data ve mesaj taşıyan başarılı bir sonuç döner.
	/// <para></para>
	/// [EN] Returns a successful result carrying data and a message.
	/// </summary>
	public static IReturn<T> Ok<T>(T? data, string? message) => new SuccessReturn<T>(data, message);

	/// <summary>
	/// [TR] Hata mesajı içeren bir sonuç döner.
	/// <para></para>
	/// [EN] Returns an error result with a message.
	/// </summary>
	public static IReturn Fail(string? message) => new ErrorReturn(message);

	/// <summary>
	/// [TR] Exception içeren bir sonuç döner.
	/// <para></para>
	/// [EN] Returns an error result with an exception.
	/// </summary>
	public static IReturn Fail(Exception? exception) => new ErrorReturn(exception);

	/// <summary>
	/// [TR] Hata mesajı ve exception içeren bir sonuç döner.
	/// <para></para>
	/// [EN] Returns an error result with a message and exception.
	/// </summary>
	public static IReturn Fail(string? message, Exception? exception) => new ErrorReturn(message, exception);

	/// <summary>
	/// [TR] Hata mesajı içeren, data tipi belirtilmiş bir sonuç döner.
	/// <para></para>
	/// [EN] Returns a typed error result with a message.
	/// </summary>
	public static IReturn<T> Fail<T>(string? message) => new ErrorReturn<T>(message, null);

	/// <summary>
	/// [TR] Hata mesajı ve exception içeren, data tipi belirtilmiş bir sonuç döner.
	/// <para></para>
	/// [EN] Returns a typed error result with a message and exception.
	/// </summary>
	public static IReturn<T> Fail<T>(string? message, Exception? exception) => new ErrorReturn<T>(message, exception);
}
