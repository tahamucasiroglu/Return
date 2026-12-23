#pragma warning disable CS1591
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Return.Abstract;
using Return.Builder;
using Return.Concrete;
using Return.Localization;

namespace Return.Factory;

/// <summary>
/// [TR] Return kutuphanesi icin statik fabrika metotlari.
/// <para></para>
/// [EN] Static factory methods for the Return library.
/// </summary>
public static class Result
{
	// ============================================================
	// OK — SUCCESS
	// ============================================================

	public static IReturn Ok() => new SuccessReturn();

	/// <summary>
	/// [TR] Mesajlı, verisiz başarı. Veri string ise bu metot seçilir ve değer mesaja yazılır;
	/// veri olarak vermek için Result.Ok&lt;string&gt;(deger) ya da Result.Ok(data: deger) yazın.
	/// <para></para>
	/// [EN] Success with a message and no data. A string argument binds here and ends up in Message;
	/// to pass it as data write Result.Ok&lt;string&gt;(value) or Result.Ok(data: value).
	/// </summary>
	public static IReturn Ok(string? message) => new SuccessReturn(message);

	public static IReturn<T> Ok<T>(T? data) => new SuccessReturn<T>(data);

	public static IReturn<T> Ok<T>(T? data, string? message) => new SuccessReturn<T>(data, message);

	// ============================================================
	// FAIL — ERROR
	// ============================================================

	public static IReturn Fail(string? message) => new ErrorReturn(message);

	public static IReturn Fail(Exception? exception) => new ErrorReturn(exception);

	public static IReturn Fail(string? message, Exception? exception) => new ErrorReturn(message, exception);

	public static IReturn<T> Fail<T>(string? message) => new ErrorReturn<T>(default(T), message, null);

	public static IReturn<T> Fail<T>(string? message, Exception? exception) => new ErrorReturn<T>(message, exception);

	// ============================================================
	// FAIL — ERROR with ErrorCode
	// ============================================================

	public static IReturn Fail(ReturnErrorCode code) => new ErrorReturn(code);

	public static IReturn Fail(ReturnErrorCode code, string? message) => new ErrorReturn(code, message);

	public static IReturn Fail(ReturnErrorCode code, Exception? exception) => new ErrorReturn(code, null, exception);

	public static IReturn Fail(ReturnErrorCode code, string? message, Exception? exception) => new ErrorReturn(code, message, exception);

	public static IReturn Fail(int errorCode, string? message) => new ErrorReturn(errorCode, message, null);

	public static IReturn<T> Fail<T>(ReturnErrorCode code) => new ErrorReturn<T>(code);

	public static IReturn<T> Fail<T>(ReturnErrorCode code, string? message) => new ErrorReturn<T>(code, message);

	public static IReturn<T> Fail<T>(ReturnErrorCode code, string? message, Exception? exception) => new ErrorReturn<T>(code, message, exception);

	// ============================================================
	// WARN — WARNING
	// ============================================================

	public static IReturn Warn(string? message) => new WarningReturn(message);

	public static IReturn Warn(string? message, Exception? exception) => new WarningReturn(message, exception);

	public static IReturn<T> Warn<T>(string? message) => new WarningReturn<T>(default(T), message, null);

	public static IReturn<T> Warn<T>(T? data, string? message) => new WarningReturn<T>(data, message);

	// ============================================================
	// WARN — WARNING with ErrorCode
	// int kodlu surum bilerek yok: Warn(5, "mesaj") veriyi 5 olan uyaridir.
	// Kendi kodunuz icin Warn((ReturnErrorCode)6001, "mesaj") yazin.
	// ============================================================

	public static IReturn Warn(ReturnErrorCode code) => new WarningReturn(code);

	public static IReturn Warn(ReturnErrorCode code, string? message) => new WarningReturn(code, message);

	public static IReturn<T> Warn<T>(ReturnErrorCode code) => new WarningReturn<T>(code);

	public static IReturn<T> Warn<T>(ReturnErrorCode code, string? message) => new WarningReturn<T>(code, message);

	// ============================================================
	// CRITICAL
	// ============================================================

	public static IReturn Critical(string? message) => new CriticalReturn(message);

	public static IReturn Critical(string? message, Exception? exception) => new CriticalReturn(message, exception);

	public static IReturn Critical(Exception? exception) => new CriticalReturn(exception);

	public static IReturn<T> Critical<T>(string? message) => new CriticalReturn<T>(default(T), message, null);

	public static IReturn<T> Critical<T>(string? message, Exception? exception) => new CriticalReturn<T>(message, exception);

	// ============================================================
	// CRITICAL with ErrorCode
	// ============================================================

	public static IReturn Critical(ReturnErrorCode code) => new CriticalReturn(code);

	public static IReturn Critical(ReturnErrorCode code, string? message) => new CriticalReturn(code, message);

	public static IReturn Critical(ReturnErrorCode code, Exception? exception) => new CriticalReturn(code, null, exception);

	public static IReturn Critical(ReturnErrorCode code, string? message, Exception? exception) => new CriticalReturn(code, message, exception);

	public static IReturn<T> Critical<T>(ReturnErrorCode code) => new CriticalReturn<T>(code);

	public static IReturn<T> Critical<T>(ReturnErrorCode code, string? message) => new CriticalReturn<T>(code, message);

	public static IReturn<T> Critical<T>(ReturnErrorCode code, string? message, Exception? exception) => new CriticalReturn<T>(code, message, exception);

	// ============================================================
	// COMBINE
	// ============================================================

	public static IReturn Combine(params IReturn[] results)
	{
		if (results is null || results.Length == 0)
			return new SuccessReturn();

		var summary = Summarize(results);
		return summary.Severity switch
		{
			Severity.Critical => new CriticalReturn(summary.Message, summary.Exception, summary.ErrorCode, null, notify: true),
			Severity.Error => new ErrorReturn(summary.Message, summary.Exception, summary.ErrorCode, null, notify: true),
			Severity.Warning => new WarningReturn(summary.Message, summary.Exception, summary.ErrorCode, null, notify: true),
			_ => new SuccessReturn()
		};
	}

	public static IReturn Combine(IEnumerable<IReturn> results) => Combine(results.ToArray());

	public static IReturn<List<T>> CombineAll<T>(params IReturn<T>[] results)
	{
		if (results is null || results.Length == 0)
			return new SuccessReturn<List<T>>(new List<T>());

		var summary = Summarize(results);
		if (summary.Severity == Severity.Critical)
			return new CriticalReturn<List<T>>(null, summary.Message, summary.Exception, summary.ErrorCode, null, notify: true);
		if (summary.Severity == Severity.Error)
			return new ErrorReturn<List<T>>(null, summary.Message, summary.Exception, summary.ErrorCode, null, notify: true);

		var dataList = results.Select(r => r.Data).Cast<T>().ToList();
		return summary.Severity == Severity.Warning
			? new WarningReturn<List<T>>(dataList, summary.Message, summary.Exception, summary.ErrorCode, null, notify: true)
			: new SuccessReturn<List<T>>(dataList);
	}

	public static IReturn<List<T>> CombineAll<T>(IEnumerable<IReturn<T>> results) => CombineAll(results.ToArray());

	// Hata varsa yalnız hatalar, yoksa yalnız uyarılar özetlenir. Mesajlar birleşir; istisna ve hata kodu
	// ilk dolu olandan gelir. Bağlam taşınmaz, çünkü hangi TraceId'nin geçerli olduğu belirsizdir.
	private static (Severity Severity, string? Message, Exception? Exception, int? ErrorCode) Summarize(IReturn[] results)
	{
		var highest = Severity.Success;
		foreach (var r in results)
		{
			var severity = r.Status
				? (r.Severity == Severity.Warning ? Severity.Warning : Severity.Success)
				: (r.Severity == Severity.Critical ? Severity.Critical : Severity.Error);
			if (severity > highest)
				highest = severity;
		}

		if (highest == Severity.Success)
			return (highest, null, null, null);

		var relevant = results.Where(r => highest == Severity.Warning ? r.Severity == Severity.Warning : !r.Status).ToList();
		var messages = relevant.Select(r => r.Message).Where(m => !string.IsNullOrEmpty(m));
		var errorCode = relevant.FirstOrDefault(r => r.ErrorCode.HasValue)?.ErrorCode;

		return (
			highest,
			ErrorMessageResolver.Resolve(string.Join(" | ", messages), errorCode),
			relevant.FirstOrDefault(r => r.Exception is not null)?.Exception,
			errorCode);
	}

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

	// ============================================================
	// FAIL — ERROR with int errorCode (mesaj localization'dan)
	// ============================================================

	public static IReturn Fail(int errorCode)
		=> new ErrorReturn(errorCode, null, null);

	public static IReturn<T> Fail<T>(int errorCode)
		=> new ErrorReturn<T>((ReturnErrorCode)errorCode);

	public static IReturn Fail(int errorCode, string? message, Exception? exception)
		=> new ErrorReturn(errorCode, message, exception);

	public static IReturn<T> Fail<T>(int errorCode, string? message)
		=> new ErrorReturn<T>((ReturnErrorCode)errorCode, message);

	public static IReturn<T> Fail<T>(int errorCode, string? message, Exception? exception)
		=> new ErrorReturn<T>((ReturnErrorCode)errorCode, message, exception);

	// ============================================================
	// CRITICAL with int errorCode
	// ============================================================

	public static IReturn Critical(int errorCode)
		=> new CriticalReturn(errorCode, null, null);

	public static IReturn Critical(int errorCode, string? message)
		=> new CriticalReturn(errorCode, message, null);

	public static IReturn Critical(int errorCode, string? message, Exception? exception)
		=> new CriticalReturn(errorCode, message, exception);

	public static IReturn<T> Critical<T>(int errorCode)
		=> new CriticalReturn<T>((ReturnErrorCode)errorCode);

	public static IReturn<T> Critical<T>(int errorCode, string? message)
		=> new CriticalReturn<T>((ReturnErrorCode)errorCode, message);

	public static IReturn<T> Critical<T>(int errorCode, string? message, Exception? exception)
		=> new CriticalReturn<T>((ReturnErrorCode)errorCode, message, exception);

	// ============================================================
	// TRY — Exception'ı otomatik IReturn'a sar
	// İptal OperationCancelled, zaman aşımından gelen iptal Timeout kodu alır.
	// ============================================================

	public static IReturn Try(Func<IReturn> action)
		=> Try(action, null);

	public static IReturn Try(Func<IReturn> action, Func<Exception, IReturn>? onError)
	{
		try { return action(); }
		catch (Exception ex) { return onError?.Invoke(ex) ?? FromException(ex); }
	}

	public static IReturn<T> Try<T>(Func<IReturn<T>> action)
		=> Try(action, null);

	public static IReturn<T> Try<T>(Func<IReturn<T>> action, Func<Exception, IReturn<T>>? onError)
	{
		try { return action(); }
		catch (Exception ex) { return onError?.Invoke(ex) ?? FromException<T>(ex); }
	}

	public static Task<IReturn> TryAsync(Func<Task<IReturn>> action)
		=> TryAsync(action, (Func<Exception, IReturn>?)null);

	public static Task<IReturn> TryAsync(Func<Task<IReturn>> action, Func<Exception, IReturn>? onError)
		=> TryAsync(action, onError != null ? ex => Task.FromResult(onError(ex)) : (Func<Exception, Task<IReturn>>?)null);

	public static async Task<IReturn> TryAsync(Func<Task<IReturn>> action, Func<Exception, Task<IReturn>>? onError)
	{
		try { return await action().ConfigureAwait(false); }
		catch (Exception ex) { return (onError != null ? await onError(ex).ConfigureAwait(false) : null) ?? FromException(ex); }
	}

	public static Task<IReturn<T>> TryAsync<T>(Func<Task<IReturn<T>>> action)
		=> TryAsync(action, (Func<Exception, IReturn<T>>?)null);

	public static Task<IReturn<T>> TryAsync<T>(Func<Task<IReturn<T>>> action, Func<Exception, IReturn<T>>? onError)
		=> TryAsync(action, onError != null ? ex => Task.FromResult(onError(ex)) : (Func<Exception, Task<IReturn<T>>>?)null);

	public static async Task<IReturn<T>> TryAsync<T>(Func<Task<IReturn<T>>> action, Func<Exception, Task<IReturn<T>>>? onError)
	{
		try { return await action().ConfigureAwait(false); }
		catch (Exception ex) { return (onError != null ? await onError(ex).ConfigureAwait(false) : null) ?? FromException<T>(ex); }
	}

	private static IReturn FromException(Exception ex) =>
		new ErrorReturn(ex.Message, ex, ErrorCodeFor(ex), null, notify: true);

	private static IReturn<T> FromException<T>(Exception ex) =>
		new ErrorReturn<T>(default, ex.Message, ex, ErrorCodeFor(ex), null, notify: true);

	// HttpClient zaman aşımını da TaskCanceledException ile bildirir; içindeki TimeoutException ayırt eder.
	private static int? ErrorCodeFor(Exception ex) => ex switch
	{
		OperationCanceledException { InnerException: TimeoutException } => (int)ReturnErrorCode.Timeout,
		OperationCanceledException => (int)ReturnErrorCode.OperationCancelled,
		_ => null
	};

	// ============================================================
	// CREATE — Fluent Builder başlangıcı
	// ============================================================

	public static Builder.ReturnBuilder Create() => new();
}
