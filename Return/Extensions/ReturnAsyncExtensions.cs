using System;
using System.Threading.Tasks;
using Return.Abstract;

namespace Return.Extensions;

/// <summary>
/// [TR] IReturn ve IReturn&lt;T&gt; için async genişletme metotları.
/// Task tabanlı MatchAsync, OnSuccessAsync, OnErrorAsync içerir.
/// <para></para>
/// [EN] Async extension methods for IReturn and IReturn&lt;T&gt;.
/// Includes Task-based MatchAsync, OnSuccessAsync, OnErrorAsync.
/// </summary>
public static class ReturnAsyncExtensions
{
	// ============================================================
	// MATCH ASYNC
	// ============================================================

	/// <summary>
	/// [TR] Sonuç başarılı ise <paramref name="onSuccess"/>, hatalı ise <paramref name="onError"/> async fonksiyonunu çalıştırır.
	/// <para></para>
	/// [EN] Executes <paramref name="onSuccess"/> if the result is successful, otherwise <paramref name="onError"/> asynchronously.
	/// </summary>
	public static async Task<TResult> MatchAsync<TResult>(
		this Task<IReturn> task,
		Func<IReturn, Task<TResult>> onSuccess,
		Func<IReturn, Task<TResult>> onError)
	{
		var result = await task.ConfigureAwait(false);
		return result.Status ? await onSuccess(result).ConfigureAwait(false) : await onError(result).ConfigureAwait(false);
	}

	/// <summary>
	/// [TR] Sonuç başarılı ise <paramref name="onSuccess"/>, hatalı ise <paramref name="onError"/> async fonksiyonunu çalıştırır.
	/// Data tipi belirtilmiş sonuçlar için overload.
	/// <para></para>
	/// [EN] Executes <paramref name="onSuccess"/> if the result is successful, otherwise <paramref name="onError"/> asynchronously.
	/// Overload for typed results.
	/// </summary>
	public static async Task<TResult> MatchAsync<T, TResult>(
		this Task<IReturn<T>> task,
		Func<T?, Task<TResult>> onSuccess,
		Func<IReturn<T>, Task<TResult>> onError)
	{
		var result = await task.ConfigureAwait(false);
		return result.Status ? await onSuccess(result.Data).ConfigureAwait(false) : await onError(result).ConfigureAwait(false);
	}

	// ============================================================
	// ON SUCCESS ASYNC
	// ============================================================

	/// <summary>
	/// [TR] Sonuç başarılı ise <paramref name="action"/> async aksiyonunu çalıştırır.
	/// <para></para>
	/// [EN] Executes <paramref name="action"/> asynchronously if the result is successful.
	/// </summary>
	public static async Task<IReturn> OnSuccessAsync(this Task<IReturn> task, Func<IReturn, Task> action)
	{
		var result = await task.ConfigureAwait(false);
		if (result.Status) await action(result).ConfigureAwait(false);
		return result;
	}

	/// <summary>
	/// [TR] Sonuç başarılı ise <paramref name="action"/> async aksiyonunu çalıştırır. Data parametresi alır.
	/// <para></para>
	/// [EN] Executes <paramref name="action"/> asynchronously if the result is successful. Receives the data parameter.
	/// </summary>
	public static async Task<IReturn<T>> OnSuccessAsync<T>(this Task<IReturn<T>> task, Func<T?, Task> action)
	{
		var result = await task.ConfigureAwait(false);
		if (result.Status) await action(result.Data).ConfigureAwait(false);
		return result;
	}

	// ============================================================
	// ON ERROR ASYNC
	// ============================================================

	/// <summary>
	/// [TR] Sonuç hatalı ise <paramref name="action"/> async aksiyonunu çalıştırır.
	/// <para></para>
	/// [EN] Executes <paramref name="action"/> asynchronously if the result is an error.
	/// </summary>
	public static async Task<IReturn> OnErrorAsync(this Task<IReturn> task, Func<IReturn, Task> action)
	{
		var result = await task.ConfigureAwait(false);
		if (!result.Status) await action(result).ConfigureAwait(false);
		return result;
	}

	/// <summary>
	/// [TR] Sonuç hatalı ise <paramref name="action"/> async aksiyonunu çalıştırır. Data tipi belirtilmiş sonuçlar için overload.
	/// <para></para>
	/// [EN] Executes <paramref name="action"/> asynchronously if the result is an error. Overload for typed results.
	/// </summary>
	public static async Task<IReturn<T>> OnErrorAsync<T>(this Task<IReturn<T>> task, Func<IReturn<T>, Task> action)
	{
		var result = await task.ConfigureAwait(false);
		if (!result.Status) await action(result).ConfigureAwait(false);
		return result;
	}

	// ============================================================
	// SYNC CALLBACKS ON TASK (fire-and-forget wrappers)
	// ============================================================

	/// <summary>
	/// [TR] Task tamamlandığında, sonuç başarılı ise <paramref name="action"/> aksiyonunu çalıştırır.
	/// <para></para>
	/// [EN] When the task completes, executes <paramref name="action"/> if the result is successful.
	/// </summary>
	public static async Task<IReturn> OnSuccess(this Task<IReturn> task, Action<IReturn> action)
	{
		var result = await task.ConfigureAwait(false);
		if (result.Status) action(result);
		return result;
	}

	/// <summary>
	/// [TR] Task tamamlandığında, sonuç başarılı ise <paramref name="action"/> aksiyonunu çalıştırır. Data parametresi alır.
	/// <para></para>
	/// [EN] When the task completes, executes <paramref name="action"/> if the result is successful. Receives the data parameter.
	/// </summary>
	public static async Task<IReturn<T>> OnSuccess<T>(this Task<IReturn<T>> task, Action<T?> action)
	{
		var result = await task.ConfigureAwait(false);
		if (result.Status) action(result.Data);
		return result;
	}

	/// <summary>
	/// [TR] Task tamamlandığında, sonuç hatalı ise <paramref name="action"/> aksiyonunu çalıştırır.
	/// <para></para>
	/// [EN] When the task completes, executes <paramref name="action"/> if the result is an error.
	/// </summary>
	public static async Task<IReturn> OnError(this Task<IReturn> task, Action<IReturn> action)
	{
		var result = await task.ConfigureAwait(false);
		if (!result.Status) action(result);
		return result;
	}

	/// <summary>
	/// [TR] Task tamamlandığında, sonuç hatalı ise <paramref name="action"/> aksiyonunu çalıştırır. Data tipi belirtilmiş sonuçlar için overload.
	/// <para></para>
	/// [EN] When the task completes, executes <paramref name="action"/> if the result is an error. Overload for typed results.
	/// </summary>
	public static async Task<IReturn<T>> OnError<T>(this Task<IReturn<T>> task, Action<IReturn<T>> action)
	{
		var result = await task.ConfigureAwait(false);
		if (!result.Status) action(result);
		return result;
	}

	// ============================================================
	// GET DATA OR DEFAULT ASYNC
	// ============================================================

	/// <summary>
	/// [TR] Task tamamlandığında Data'yı döner; null ise varsayılan değeri döner.
	/// <para></para>
	/// [EN] When the task completes, returns the data, or a default value if null.
	/// </summary>
	public static async Task<T?> GetDataOrDefaultAsync<T>(this Task<IReturn<T>> task, T? defaultValue = default)
	{
		var result = await task.ConfigureAwait(false);
		return result.IsDataNull ? defaultValue : result.Data;
	}

	// ============================================================
	// IS SUCCESS / IS ERROR ASYNC
	// ============================================================

	/// <summary>
	/// [TR] Task tamamlandığında sonucun başarılı olup olmadığını döner.
	/// <para></para>
	/// [EN] When the task completes, returns whether the result is successful.
	/// </summary>
	public static async Task<bool> IsSuccessAsync(this Task<IReturn> task)
	{
		var result = await task.ConfigureAwait(false);
		return result.Status;
	}

	/// <summary>
	/// [TR] Task tamamlandığında sonucun hata olup olmadığını döner.
	/// <para></para>
	/// [EN] When the task completes, returns whether the result is an error.
	/// </summary>
	public static async Task<bool> IsErrorAsync(this Task<IReturn> task)
	{
		var result = await task.ConfigureAwait(false);
		return !result.Status;
	}
}
