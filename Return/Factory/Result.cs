using System;
using Return.Abstract;
using Return.Concrete;

namespace Return.Factory;

/// <summary>
/// [TR] Return kütüphanesi için statik fabrika metotları.
/// <c>Result.Ok()</c>, <c>Result.Fail()</c>, <c>Result.Warn()</c>, <c>Result.Critical()</c>
/// gibi kısa yollarla IReturn oluşturmayı sağlar.
/// <para></para>
/// [EN] Static factory methods for the Return library.
/// Provides shortcuts like <c>Result.Ok()</c>, <c>Result.Fail()</c>, <c>Result.Warn()</c>, <c>Result.Critical()</c>
/// to create IReturn instances.
/// </summary>
public static class Result
{
	// ============================================================
	// OK — SUCCESS
	// ============================================================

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

	// ============================================================
	// FAIL — ERROR
	// ============================================================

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
	public static IReturn<T> Fail<T>(string? message) => new ErrorReturn<T>(default, message, null);

	/// <summary>
	/// [TR] Hata mesajı ve exception içeren, data tipi belirtilmiş bir sonuç döner.
	/// <para></para>
	/// [EN] Returns a typed error result with a message and exception.
	/// </summary>
	public static IReturn<T> Fail<T>(string? message, Exception? exception) => new ErrorReturn<T>(message, exception);

	// ============================================================
	// WARN — WARNING
	// ============================================================

	/// <summary>
	/// [TR] Uyarı mesajı içeren başarılı bir sonuç döner (Status = true, Severity = Warning).
	/// <para></para>
	/// [EN] Returns a successful result with a warning message (Status = true, Severity = Warning).
	/// </summary>
	public static IReturn Warn(string? message) => new WarningReturn(message);

	/// <summary>
	/// [TR] Uyarı mesajı ve exception içeren başarılı bir sonuç döner.
	/// <para></para>
	/// [EN] Returns a successful result with a warning message and exception.
	/// </summary>
	public static IReturn Warn(string? message, Exception? exception) => new WarningReturn(message, exception);

	/// <summary>
	/// [TR] Uyarı mesajı içeren, data tipi belirtilmiş bir sonuç döner.
	/// <para></para>
	/// [EN] Returns a typed result with a warning message.
	/// </summary>
	public static IReturn<T> Warn<T>(string? message) => new WarningReturn<T>(default, message, null);

	/// <summary>
	/// [TR] Data ve uyarı mesajı taşıyan bir sonuç döner.
	/// <para></para>
	/// [EN] Returns a result carrying data with a warning message.
	/// </summary>
	public static IReturn<T> Warn<T>(T? data, string? message) => new WarningReturn<T>(data, message);

	// ============================================================
	// CRITICAL
	// ============================================================

	/// <summary>
	/// [TR] Kritik hata mesajı içeren bir sonuç döner (Status = false, Severity = Critical).
	/// <para></para>
	/// [EN] Returns a critical error result with a message (Status = false, Severity = Critical).
	/// </summary>
	public static IReturn Critical(string? message) => new CriticalReturn(message);

	/// <summary>
	/// [TR] Kritik hata mesajı ve exception içeren bir sonuç döner.
	/// <para></para>
	/// [EN] Returns a critical error result with a message and exception.
	/// </summary>
	public static IReturn Critical(string? message, Exception? exception) => new CriticalReturn(message, exception);

	/// <summary>
	/// [TR] Exception içeren kritik hata sonucu döner.
	/// <para></para>
	/// [EN] Returns a critical error result with an exception.
	/// </summary>
	public static IReturn Critical(Exception? exception) => new CriticalReturn(exception);

	/// <summary>
	/// [TR] Kritik hata mesajı içeren, data tipi belirtilmiş bir sonuç döner.
	/// <para></para>
	/// [EN] Returns a typed critical error result with a message.
	/// </summary>
	public static IReturn<T> Critical<T>(string? message) => new CriticalReturn<T>(default, message, null);

	/// <summary>
	/// [TR] Kritik hata mesajı ve exception içeren, data tipi belirtilmiş bir sonuç döner.
	/// <para></para>
	/// [EN] Returns a typed critical error result with a message and exception.
	/// </summary>
	public static IReturn<T> Critical<T>(string? message, Exception? exception) => new CriticalReturn<T>(message, exception);
}
