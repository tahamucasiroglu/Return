#pragma warning disable CS1591
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Return.Abstract;
using Return.Factory;

namespace Return.Extensions;

/// <summary>
/// [TR] IReturn ve IReturn&lt;T&gt; icin async genisleme metotlari.
/// Task tabanli MatchAsync, OnSuccessAsync, OnErrorAsync, MapAsync, BindAsync, TapAsync, EnsureAsync,
/// severity-based async callback'ler, SwitchAsync, WhenAllReturn, WhenAnyReturn, CombineAllAsync icerir.
/// <para></para>
/// [EN] Async extension methods for IReturn and IReturn&lt;T&gt;.
/// Includes Task-based MatchAsync, OnSuccessAsync, OnErrorAsync, MapAsync, BindAsync, TapAsync, EnsureAsync,
/// severity-based async callbacks, SwitchAsync, WhenAllReturn, WhenAnyReturn, CombineAllAsync.
/// </summary>
public static class ReturnAsyncExtensions
{
	// ============================================================
	// MATCH ASYNC
	// ============================================================

	public static async Task<TResult> MatchAsync<TResult>(
		this Task<IReturn> task,
		Func<IReturn, Task<TResult>> onSuccess,
		Func<IReturn, Task<TResult>> onError)
	{
		var result = await task.ConfigureAwait(false);
		return result.Status ? await onSuccess(result).ConfigureAwait(false) : await onError(result).ConfigureAwait(false);
	}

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

	public static async Task<IReturn> OnSuccessAsync(this Task<IReturn> task, Func<IReturn, Task> action)
	{
		var result = await task.ConfigureAwait(false);
		if (result.Status) await action(result).ConfigureAwait(false);
		return result;
	}

	public static async Task<IReturn<T>> OnSuccessAsync<T>(this Task<IReturn<T>> task, Func<T?, Task> action)
	{
		var result = await task.ConfigureAwait(false);
		if (result.Status) await action(result.Data).ConfigureAwait(false);
		return result;
	}

	// ============================================================
	// ON ERROR ASYNC
	// ============================================================

	public static async Task<IReturn> OnErrorAsync(this Task<IReturn> task, Func<IReturn, Task> action)
	{
		var result = await task.ConfigureAwait(false);
		if (!result.Status) await action(result).ConfigureAwait(false);
		return result;
	}

	public static async Task<IReturn<T>> OnErrorAsync<T>(this Task<IReturn<T>> task, Func<IReturn<T>, Task> action)
	{
		var result = await task.ConfigureAwait(false);
		if (!result.Status) await action(result).ConfigureAwait(false);
		return result;
	}

	// ============================================================
	// CALLBACKS ON TASK
	// Func<..., Task> alan sürümler olmasa async lambda Action'a async void olarak bağlanır:
	// beklenmez ve istisnası yakalanamaz.
	// ============================================================

	public static Task<IReturn> OnSuccess(this Task<IReturn> task, Func<IReturn, Task> action)
		=> task.OnSuccessAsync(action);

	public static Task<IReturn<T>> OnSuccess<T>(this Task<IReturn<T>> task, Func<T?, Task> action)
		=> task.OnSuccessAsync(action);

	public static Task<IReturn> OnError(this Task<IReturn> task, Func<IReturn, Task> action)
		=> task.OnErrorAsync(action);

	public static Task<IReturn<T>> OnError<T>(this Task<IReturn<T>> task, Func<IReturn<T>, Task> action)
		=> task.OnErrorAsync(action);

	public static async Task<IReturn> OnSuccess(this Task<IReturn> task, Action<IReturn> action)
	{
		var result = await task.ConfigureAwait(false);
		if (result.Status) action(result);
		return result;
	}

	public static async Task<IReturn<T>> OnSuccess<T>(this Task<IReturn<T>> task, Action<T?> action)
	{
		var result = await task.ConfigureAwait(false);
		if (result.Status) action(result.Data);
		return result;
	}

	public static async Task<IReturn> OnError(this Task<IReturn> task, Action<IReturn> action)
	{
		var result = await task.ConfigureAwait(false);
		if (!result.Status) action(result);
		return result;
	}

	public static async Task<IReturn<T>> OnError<T>(this Task<IReturn<T>> task, Action<IReturn<T>> action)
	{
		var result = await task.ConfigureAwait(false);
		if (!result.Status) action(result);
		return result;
	}

	// ============================================================
	// GET DATA OR DEFAULT ASYNC
	// ============================================================

	public static async Task<T?> GetDataOrDefaultAsync<T>(this Task<IReturn<T>> task, T? defaultValue = default)
	{
		var result = await task.ConfigureAwait(false);
		return ReturnExtensions.HasNoData(result) ? defaultValue : result.Data;
	}

	// ============================================================
	// IS SUCCESS / IS ERROR ASYNC
	// ============================================================

	public static async Task<bool> IsSuccessAsync(this Task<IReturn> task)
	{
		var result = await task.ConfigureAwait(false);
		return result.Status;
	}

	public static async Task<bool> IsErrorAsync(this Task<IReturn> task)
	{
		var result = await task.ConfigureAwait(false);
		return !result.Status;
	}

	public static async Task<bool> IsSuccessAsync<T>(this Task<IReturn<T>> task)
	{
		var result = await task.ConfigureAwait(false);
		return result.Status;
	}

	public static async Task<bool> IsErrorAsync<T>(this Task<IReturn<T>> task)
	{
		var result = await task.ConfigureAwait(false);
		return !result.Status;
	}

	// ============================================================
	// MAP ASYNC — Data'yi async donusturur. Basarisizsa aynen gecer.
	// ============================================================

	public static async Task<IReturn<TResult>> MapAsync<T, TResult>(this Task<IReturn<T>> task, Func<T?, Task<TResult?>> mapper)
	{
		var result = await task.ConfigureAwait(false);
		if (!result.Status) return ResultCarrier.Failure<T, TResult>(result);
		var mapped = await mapper(result.Data).ConfigureAwait(false);
		return ResultCarrier.Success(result, mapped);
	}

	public static async Task<IReturn<TResult>> MapAsync<T, TResult>(this Task<IReturn<T>> task, Func<T?, TResult?> mapper)
	{
		var result = await task.ConfigureAwait(false);
		if (!result.Status) return ResultCarrier.Failure<T, TResult>(result);
		return ResultCarrier.Success(result, mapper(result.Data));
	}

	// ============================================================
	// BIND ASYNC — Monadic bind. Basarisizsa aynen gecer.
	// ============================================================

	public static async Task<IReturn<TResult>> BindAsync<T, TResult>(this Task<IReturn<T>> task, Func<T?, Task<IReturn<TResult>>> bind)
	{
		var result = await task.ConfigureAwait(false);
		if (!result.Status) return ResultCarrier.Failure<T, TResult>(result);
		return await bind(result.Data).ConfigureAwait(false);
	}

	public static async Task<IReturn<TResult>> BindAsync<T, TResult>(this Task<IReturn<T>> task, Func<T?, IReturn<TResult>> bind)
	{
		var result = await task.ConfigureAwait(false);
		if (!result.Status) return ResultCarrier.Failure<T, TResult>(result);
		return bind(result.Data);
	}

	// ============================================================
	// TAP ASYNC — Side-effect. Sonuc degismez.
	// ============================================================

	public static async Task<IReturn> TapAsync(this Task<IReturn> task, Func<IReturn, Task> action)
	{
		var result = await task.ConfigureAwait(false);
		await action(result).ConfigureAwait(false);
		return result;
	}

	public static async Task<IReturn<T>> TapAsync<T>(this Task<IReturn<T>> task, Func<T?, Task> action)
	{
		var result = await task.ConfigureAwait(false);
		if (result.Status) await action(result.Data).ConfigureAwait(false);
		return result;
	}

	public static async Task<IReturn> TapAsync(this Task<IReturn> task, Action<IReturn> action)
	{
		var result = await task.ConfigureAwait(false);
		action(result);
		return result;
	}

	public static async Task<IReturn<T>> TapAsync<T>(this Task<IReturn<T>> task, Action<T?> action)
	{
		var result = await task.ConfigureAwait(false);
		if (result.Status) action(result.Data);
		return result;
	}

	// ============================================================
	// ENSURE ASYNC — Validation. Kosul saglanmazsa Fail doner.
	// ============================================================

	public static async Task<IReturn<T>> EnsureAsync<T>(this Task<IReturn<T>> task, Func<T?, Task<bool>> predicate, string? errorMessage = null)
	{
		var result = await task.ConfigureAwait(false);
		if (!result.Status) return result;
		var valid = await predicate(result.Data).ConfigureAwait(false);
		return valid ? result : ResultCarrier.ConditionFailed(result, errorMessage, null);
	}

	public static async Task<IReturn<T>> EnsureAsync<T>(this Task<IReturn<T>> task, Func<T?, Task<bool>> predicate, int errorCode, string? errorMessage = null)
	{
		var result = await task.ConfigureAwait(false);
		if (!result.Status) return result;
		var valid = await predicate(result.Data).ConfigureAwait(false);
		return valid ? result : ResultCarrier.ConditionFailed(result, errorMessage, errorCode);
	}

	// ============================================================
	// ON WARNING / ON CRITICAL ASYNC
	// ============================================================

	public static async Task<IReturn> OnWarningAsync(this Task<IReturn> task, Func<IReturn, Task> action)
	{
		var result = await task.ConfigureAwait(false);
		if (result.Status && result.Severity == Severity.Warning) await action(result).ConfigureAwait(false);
		return result;
	}

	public static async Task<IReturn<T>> OnWarningAsync<T>(this Task<IReturn<T>> task, Func<IReturn<T>, Task> action)
	{
		var result = await task.ConfigureAwait(false);
		if (result.Status && result.Severity == Severity.Warning) await action(result).ConfigureAwait(false);
		return result;
	}

	public static async Task<IReturn> OnCriticalAsync(this Task<IReturn> task, Func<IReturn, Task> action)
	{
		var result = await task.ConfigureAwait(false);
		if (!result.Status && result.Severity == Severity.Critical) await action(result).ConfigureAwait(false);
		return result;
	}

	public static async Task<IReturn<T>> OnCriticalAsync<T>(this Task<IReturn<T>> task, Func<IReturn<T>, Task> action)
	{
		var result = await task.ConfigureAwait(false);
		if (!result.Status && result.Severity == Severity.Critical) await action(result).ConfigureAwait(false);
		return result;
	}

	// ============================================================
	// SWITCH ASYNC — 4-durumlu async pattern match
	// ============================================================

	public static async Task<TResult> SwitchAsync<TResult>(
		this Task<IReturn> task,
		Func<IReturn, Task<TResult>> onSuccess,
		Func<IReturn, Task<TResult>> onWarning,
		Func<IReturn, Task<TResult>> onError,
		Func<IReturn, Task<TResult>> onCritical)
	{
		var result = await task.ConfigureAwait(false);
		return result.Severity switch
		{
			Severity.Success => await onSuccess(result).ConfigureAwait(false),
			Severity.Warning => await onWarning(result).ConfigureAwait(false),
			Severity.Error => await onError(result).ConfigureAwait(false),
			Severity.Critical => await onCritical(result).ConfigureAwait(false),
			_ => await onError(result).ConfigureAwait(false)
		};
	}

	public static async Task<TResult> SwitchAsync<T, TResult>(
		this Task<IReturn<T>> task,
		Func<T?, Task<TResult>> onSuccess,
		Func<IReturn<T>, Task<TResult>> onWarning,
		Func<IReturn<T>, Task<TResult>> onError,
		Func<IReturn<T>, Task<TResult>> onCritical)
	{
		var result = await task.ConfigureAwait(false);
		return result.Severity switch
		{
			Severity.Success => await onSuccess(result.Data).ConfigureAwait(false),
			Severity.Warning => await onWarning(result).ConfigureAwait(false),
			Severity.Error => await onError(result).ConfigureAwait(false),
			Severity.Critical => await onCritical(result).ConfigureAwait(false),
			_ => await onError(result).ConfigureAwait(false)
		};
	}

	// ============================================================
	// WHEN ALL RETURN — Paralel calistir, tumunu bekle
	// ============================================================

	public static async Task<IReturn> WhenAllReturn(params Task<IReturn>[] tasks)
	{
		var results = await Task.WhenAll(tasks).ConfigureAwait(false);
		return Result.Combine(results);
	}

	public static async Task<IReturn> WhenAllReturn(this IEnumerable<Task<IReturn>> tasks)
	{
		var arr = tasks as Task<IReturn>[] ?? tasks.ToArray();
		var results = await Task.WhenAll(arr).ConfigureAwait(false);
		return Result.Combine(results);
	}

	public static async Task<IReturn> WhenAllReturn<T>(this IEnumerable<Task<IReturn<T>>> tasks)
	{
		var results = await Task.WhenAll(tasks).ConfigureAwait(false);
		return Result.Combine(results);
	}

	// ============================================================
	// WHEN ANY RETURN — Ilk tamamlanan sonucu doner
	// ============================================================

	public static async Task<IReturn> WhenAnyReturn(params Task<IReturn>[] tasks)
	{
		var completed = await Task.WhenAny(tasks).ConfigureAwait(false);
		return await completed.ConfigureAwait(false);
	}

	public static async Task<IReturn> WhenAnyReturn(this IEnumerable<Task<IReturn>> tasks)
	{
		var completed = await Task.WhenAny(tasks).ConfigureAwait(false);
		return await completed.ConfigureAwait(false);
	}

	public static async Task<IReturn<T>> WhenAnyReturn<T>(this IEnumerable<Task<IReturn<T>>> tasks)
	{
		var completed = await Task.WhenAny(tasks).ConfigureAwait(false);
		return await completed.ConfigureAwait(false);
	}

	// ============================================================
	// COMBINE ALL ASYNC — Generic versiyon, tum datalari toplar
	// ============================================================

	public static async Task<IReturn<List<T>>> CombineAllAsync<T>(params Task<IReturn<T>>[] tasks)
	{
		var results = await Task.WhenAll(tasks).ConfigureAwait(false);
		return Result.CombineAll(results);
	}

	public static async Task<IReturn<List<T>>> CombineAllAsync<T>(this IEnumerable<Task<IReturn<T>>> tasks)
	{
		var arr = tasks as Task<IReturn<T>>[] ?? tasks.ToArray();
		var results = await Task.WhenAll(arr).ConfigureAwait(false);
		return Result.CombineAll(results);
	}

	// ============================================================
	// IRETURN ALICILI SURUMLER — Eldeki sonuctan async zincir baslatir
	// ============================================================

	public static Task<IReturn> OnSuccessAsync(this IReturn result, Func<IReturn, Task> action)
		=> Task.FromResult(result).OnSuccessAsync(action);

	public static Task<IReturn<T>> OnSuccessAsync<T>(this IReturn<T> result, Func<T?, Task> action)
		=> Task.FromResult(result).OnSuccessAsync(action);

	public static Task<IReturn> OnErrorAsync(this IReturn result, Func<IReturn, Task> action)
		=> Task.FromResult(result).OnErrorAsync(action);

	public static Task<IReturn<T>> OnErrorAsync<T>(this IReturn<T> result, Func<IReturn<T>, Task> action)
		=> Task.FromResult(result).OnErrorAsync(action);

	public static Task<IReturn> TapAsync(this IReturn result, Func<IReturn, Task> action)
		=> Task.FromResult(result).TapAsync(action);

	public static Task<IReturn<T>> TapAsync<T>(this IReturn<T> result, Func<T?, Task> action)
		=> Task.FromResult(result).TapAsync(action);

	public static Task<IReturn<TResult>> MapAsync<T, TResult>(this IReturn<T> result, Func<T?, Task<TResult?>> mapper)
		=> Task.FromResult(result).MapAsync(mapper);

	public static Task<IReturn<TResult>> BindAsync<T, TResult>(this IReturn<T> result, Func<T?, Task<IReturn<TResult>>> bind)
		=> Task.FromResult(result).BindAsync(bind);

	public static Task<IReturn<T>> EnsureAsync<T>(this IReturn<T> result, Func<T?, Task<bool>> predicate, string? errorMessage = null)
		=> Task.FromResult(result).EnsureAsync(predicate, errorMessage);

	public static Task<IReturn<T>> EnsureAsync<T>(this IReturn<T> result, Func<T?, Task<bool>> predicate, int errorCode, string? errorMessage = null)
		=> Task.FromResult(result).EnsureAsync(predicate, errorCode, errorMessage);
}
