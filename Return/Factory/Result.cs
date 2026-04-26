using System;
using System.Collections.Generic;
using System.Linq;
using Return.Abstract;
using Return.Concrete;

namespace Return.Factory;

/// <summary>
/// [TR] Return kutuphanesi icin statik fabrika metotlari.
/// Result.Ok(), Result.Fail(), Result.Warn(), Result.Critical()
/// gibi kisa yollarla IReturn olusturmayi saglar.
/// <para></para>
/// [EN] Static factory methods for the Return library.
/// Provides shortcuts like Result.Ok(), Result.Fail(), Result.Warn(), Result.Critical()
/// to create IReturn instances.
/// </summary>
public static class Result
{
	// ============================================================
	// OK — SUCCESS
	// ============================================================

	/// <summary>
	/// [TR] Basarili, data icermeyen bir sonuc doner.
	/// <para></para>
	/// [EN] Returns a successful result without data.
	/// </summary>
	public static IReturn Ok() => new SuccessReturn();

	/// <summary>
	/// [TR] Mesaj iceren basarili bir sonuc doner.
	/// <para></para>
	/// [EN] Returns a successful result with a message.
	/// </summary>
	public static IReturn Ok(string? message) => new SuccessReturn(message);

	/// <summary>
	/// [TR] Data tasiyan basarili bir sonuc doner.
	/// <para></para>
	/// [EN] Returns a successful result carrying data.
	/// </summary>
	public static IReturn<T> Ok<T>(T? data) => new SuccessReturn<T>(data);

	/// <summary>
	/// [TR] Data ve mesaj tasiyan basarili bir sonuc doner.
	/// <para></para>
	/// [EN] Returns a successful result carrying data and a message.
	/// </summary>
	public static IReturn<T> Ok<T>(T? data, string? message) => new SuccessReturn<T>(data, message);

	// ============================================================
	// FAIL — ERROR
	// ============================================================

	/// <summary>
	/// [TR] Hata mesaji iceren bir sonuc doner.
	/// <para></para>
	/// [EN] Returns an error result with a message.
	/// </summary>
	public static IReturn Fail(string? message) => new ErrorReturn(message);

	/// <summary>
	/// [TR] Exception iceren bir sonuc doner.
	/// <para></para>
	/// [EN] Returns an error result with an exception.
	/// </summary>
	public static IReturn Fail(Exception? exception) => new ErrorReturn(exception);

	/// <summary>
	/// [TR] Hata mesaji ve exception iceren bir sonuc doner.
	/// <para></para>
	/// [EN] Returns an error result with a message and exception.
	/// </summary>
	public static IReturn Fail(string? message, Exception? exception) => new ErrorReturn(message, exception);

	/// <summary>
	/// [TR] Hata mesaji iceren, data tipi belirtilmis bir sonuc doner.
	/// <para></para>
	/// [EN] Returns a typed error result with a message.
	/// </summary>
	public static IReturn<T> Fail<T>(string? message) => new ErrorReturn<T>(default, message, null);

	/// <summary>
	/// [TR] Hata mesaji ve exception iceren, data tipi belirtilmis bir sonuc doner.
	/// <para></para>
	/// [EN] Returns a typed error result with a message and exception.
	/// </summary>
	public static IReturn<T> Fail<T>(string? message, Exception? exception) => new ErrorReturn<T>(message, exception);

	// ============================================================
	// WARN — WARNING
	// ============================================================

	/// <summary>
	/// [TR] Uyari mesaji iceren basarili bir sonuc doner (Status = true, Severity = Warning).
	/// <para></para>
	/// [EN] Returns a successful result with a warning message (Status = true, Severity = Warning).
	/// </summary>
	public static IReturn Warn(string? message) => new WarningReturn(message);

	/// <summary>
	/// [TR] Uyari mesaji ve exception iceren basarili bir sonuc doner.
	/// <para></para>
	/// [EN] Returns a successful result with a warning message and exception.
	/// </summary>
	public static IReturn Warn(string? message, Exception? exception) => new WarningReturn(message, exception);

	/// <summary>
	/// [TR] Uyari mesaji iceren, data tipi belirtilmis bir sonuc doner.
	/// <para></para>
	/// [EN] Returns a typed result with a warning message.
	/// </summary>
	public static IReturn<T> Warn<T>(string? message) => new WarningReturn<T>(default, message, null);

	/// <summary>
	/// [TR] Data ve uyari mesaji tasiyan bir sonuc doner.
	/// <para></para>
	/// [EN] Returns a result carrying data with a warning message.
	/// </summary>
	public static IReturn<T> Warn<T>(T? data, string? message) => new WarningReturn<T>(data, message);

	// ============================================================
	// CRITICAL
	// ============================================================

	/// <summary>
	/// [TR] Kritik hata mesaji iceren bir sonuc doner (Status = false, Severity = Critical).
	/// <para></para>
	/// [EN] Returns a critical error result with a message (Status = false, Severity = Critical).
	/// </summary>
	public static IReturn Critical(string? message) => new CriticalReturn(message);

	/// <summary>
	/// [TR] Kritik hata mesaji ve exception iceren bir sonuc doner.
	/// <para></para>
	/// [EN] Returns a critical error result with a message and exception.
	/// </summary>
	public static IReturn Critical(string? message, Exception? exception) => new CriticalReturn(message, exception);

	/// <summary>
	/// [TR] Exception iceren kritik hata sonucu doner.
	/// <para></para>
	/// [EN] Returns a critical error result with an exception.
	/// </summary>
	public static IReturn Critical(Exception? exception) => new CriticalReturn(exception);

	/// <summary>
	/// [TR] Kritik hata mesaji iceren, data tipi belirtilmis bir sonuc doner.
	/// <para></para>
	/// [EN] Returns a typed critical error result with a message.
	/// </summary>
	public static IReturn<T> Critical<T>(string? message) => new CriticalReturn<T>(default, message, null);

	/// <summary>
	/// [TR] Kritik hata mesaji ve exception iceren, data tipi belirtilmis bir sonuc doner.
	/// <para></para>
	/// [EN] Returns a typed critical error result with a message and exception.
	/// </summary>
	public static IReturn<T> Critical<T>(string? message, Exception? exception) => new CriticalReturn<T>(message, exception);

	// ============================================================
	// COMBINE — BIRDEN FAZLA SONUCU BIRLESTIRME
	// ============================================================

	/// <summary>
	/// [TR] Birden fazla IReturn'u birlestirir. Hepsi basarili ise SuccessReturn,
	/// herhangi biri basarisiz ise ErrorReturn doner.
	/// Hata mesajlari " | " ile birlestirilir, ilk exception donulur.
	/// <para></para>
	/// [EN] Combines multiple IReturn instances. Returns SuccessReturn if all succeed,
	/// ErrorReturn if any fail. Error messages joined with " | ", first exception returned.
	/// </summary>
	public static IReturn Combine(params IReturn[] results)
	{
		if (results is null || results.Length == 0)
			return new SuccessReturn();

		var errors = new List<IReturn>();
		foreach (var r in results)
		{
			if (!r.Status)
				errors.Add(r);
		}

		if (errors.Count == 0)
			return new SuccessReturn();

		var messages = errors
			.Where(e => !string.IsNullOrEmpty(e.Message))
			.Select(e => e.Message);
		var combinedMessage = messages.Any() ? string.Join(" | ", messages) : null;

		var firstException = errors.FirstOrDefault(e => e.Exception is not null)?.Exception;

		return new ErrorReturn(combinedMessage, firstException);
	}

	/// <summary>
	/// [TR] Birden fazla IReturn'u birlestirir (IEnumerable overload).
	/// <para></para>
	/// [EN] Combines multiple IReturn instances (IEnumerable overload).
	/// </summary>
	public static IReturn Combine(IEnumerable<IReturn> results) => Combine(results.ToArray());

	/// <summary>
	/// [TR] Birden fazla IReturn T yi birlestirir. Hepsi basarili ise data listesi ile basarili sonuc doner,
	/// herhangi biri basarisiz ise hatali sonuc doner.
	/// <para></para>
	/// [EN] Combines multiple typed IReturn instances. Returns success with data list if all succeed,
	/// error if any fail.
	/// </summary>
	public static IReturn<List<T>> CombineAll<T>(params IReturn<T>[] results)
	{
		if (results is null || results.Length == 0)
			return new SuccessReturn<List<T>>(new List<T>());

		var errors = new List<IReturn>();
		foreach (var r in results)
		{
			if (!r.Status)
				errors.Add(r);
		}

		if (errors.Count > 0)
		{
			var messages = errors
				.Where(e => !string.IsNullOrEmpty(e.Message))
				.Select(e => e.Message);
			var combinedMessage = messages.Any() ? string.Join(" | ", messages) : null;
			var firstException = errors.FirstOrDefault(e => e.Exception is not null)?.Exception;

			return new ErrorReturn<List<T>>(default, combinedMessage, firstException);
		}

		var dataList = results.Select(r => r.Data).Cast<T>().ToList();
		return new SuccessReturn<List<T>>(dataList);
	}

	/// <summary>
	/// [TR] Birden fazla IReturn T yi birlestirir (IEnumerable overload).
	/// <para></para>
	/// [EN] Combines multiple typed IReturn instances (IEnumerable overload).
	/// </summary>
	public static IReturn<List<T>> CombineAll<T>(IEnumerable<IReturn<T>> results) => CombineAll(results.ToArray());

	/// <summary>
	/// [TR] Verilen sonuclarin tumu basarili mi kontrol eder.
	/// <para></para>
	/// [EN] Checks if all given results are successful.
	/// </summary>
	public static bool AllSuccess(params IReturn[] results)
	{
		if (results is null || results.Length == 0)
			return true;

		foreach (var r in results)
		{
			if (!r.Status)
				return false;
		}
		return true;
	}

	/// <summary>
	/// [TR] Verilen sonuclarda en az bir basarisiz var mi kontrol eder.
	/// <para></para>
	/// [EN] Checks if any of the given results has failed.
	/// </summary>
	public static bool AnyFail(params IReturn[] results)
	{
		if (results is null || results.Length == 0)
			return false;

		foreach (var r in results)
		{
			if (!r.Status)
				return true;
		}
		return false;
	}
	}
