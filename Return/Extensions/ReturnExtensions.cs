#pragma warning disable CS1591
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Return.Abstract;

namespace Return.Extensions;

/// <summary>
/// [TR] IReturn ve IReturn&lt;T&gt; icin genisleme metotlari.
/// Match, OnSuccess, OnError, Map, Bind, Tap, Ensure, Switch, severity-based callback'ler icerir.
/// <para></para>
/// [EN] Extension methods for IReturn and IReturn&lt;T&gt;.
/// Includes Match, OnSuccess, OnError, Map, Bind, Tap, Ensure, Switch, severity-based callbacks.
/// </summary>
public static class ReturnExtensions
{
	// ============================================================
	// IS SUCCESS / IS ERROR
	// ============================================================

	public static bool IsSuccess(this IReturn result) => result.Status;

	public static bool IsError(this IReturn result) => !result.Status;

	public static T? GetDataOrDefault<T>(this IReturn<T> result, T? defaultValue = default) =>
		HasNoData(result) ? defaultValue : result.Data;

	// Değer tiplerinde Data hiç null olmaz; başarısız sonuçtaki default(T) "veri yok" demektir.
	// Bilerek veri taşıyan hatalı sonuçlar (ör. kısmi veri) korunur.
	internal static bool HasNoData<T>(IReturn<T> result) =>
		result.IsDataNull || (!result.Status && EqualityComparer<T>.Default.Equals(result.Data!, default!));

	// ============================================================
	// MATCH
	// ============================================================

	public static TResult Match<TResult>(
		this IReturn result,
		Func<IReturn, TResult> onSuccess,
		Func<IReturn, TResult> onError) =>
		result.Status ? onSuccess(result) : onError(result);

	public static TResult Match<T, TResult>(
		this IReturn<T> result,
		Func<T?, TResult> onSuccess,
		Func<IReturn<T>, TResult> onError) =>
		result.Status ? onSuccess(result.Data) : onError(result);

	// ============================================================
	// ON SUCCESS / ON ERROR
	// Async is icin OnSuccessAsync / OnErrorAsync / TapAsync kullanin. Buradaki Action'a verilen
	// async lambda async void olur: beklenmez, istisnasi yakalanamaz.
	// ============================================================

	public static IReturn OnSuccess(this IReturn result, Action<IReturn> action)
	{
		if (result.Status) action(result);
		return result;
	}

	public static IReturn<T> OnSuccess<T>(this IReturn<T> result, Action<T?> action)
	{
		if (result.Status) action(result.Data);
		return result;
	}

	public static IReturn OnError(this IReturn result, Action<IReturn> action)
	{
		if (!result.Status) action(result);
		return result;
	}

	public static IReturn<T> OnError<T>(this IReturn<T> result, Action<IReturn<T>> action)
	{
		if (!result.Status) action(result);
		return result;
	}

	// ============================================================
	// MAP — Data'yi donusturur. Basarisizsa aynen gecer.
	// Mesaj, hata kodu, onem seviyesi ve baglam her iki durumda da tasinir.
	// ============================================================

	public static IReturn<TResult> Map<T, TResult>(this IReturn<T> result, Func<T?, TResult?> mapper)
	{
		if (!result.Status) return ResultCarrier.Failure<T, TResult>(result);
		return ResultCarrier.Success(result, mapper(result.Data));
	}

	// ============================================================
	// BIND — Monadic bind. Basarisizsa aynen gecer.
	// ============================================================

	public static IReturn<TResult> Bind<T, TResult>(this IReturn<T> result, Func<T?, IReturn<TResult>> bind)
	{
		if (!result.Status) return ResultCarrier.Failure<T, TResult>(result);
		return bind(result.Data);
	}

	// ============================================================
	// TAP — Side-effect. Sonuc degismez.
	// ============================================================

	public static IReturn Tap(this IReturn result, Action<IReturn> action)
	{
		action(result);
		return result;
	}

	public static IReturn<T> Tap<T>(this IReturn<T> result, Action<T?> action)
	{
		if (result.Status) action(result.Data);
		return result;
	}

	// ============================================================
	// ENSURE — Validation. Kosul saglanmazsa Fail doner.
	// ============================================================

	public static IReturn<T> Ensure<T>(this IReturn<T> result, Func<T?, bool> predicate, string? errorMessage = null)
	{
		if (!result.Status) return result;
		return predicate(result.Data) ? result : ResultCarrier.ConditionFailed(result, errorMessage, null);
	}

	public static IReturn<T> Ensure<T>(this IReturn<T> result, Func<T?, bool> predicate, int errorCode, string? errorMessage = null)
	{
		if (!result.Status) return result;
		return predicate(result.Data) ? result : ResultCarrier.ConditionFailed(result, errorMessage, errorCode);
	}

	// ============================================================
	// ON WARNING / ON CRITICAL — Severity-based callbacks
	// ============================================================

	public static IReturn OnWarning(this IReturn result, Action<IReturn> action)
	{
		if (result.Status && result.Severity == Severity.Warning) action(result);
		return result;
	}

	public static IReturn<T> OnWarning<T>(this IReturn<T> result, Action<IReturn<T>> action)
	{
		if (result.Status && result.Severity == Severity.Warning) action(result);
		return result;
	}

	public static IReturn OnCritical(this IReturn result, Action<IReturn> action)
	{
		if (!result.Status && result.Severity == Severity.Critical) action(result);
		return result;
	}

	public static IReturn<T> OnCritical<T>(this IReturn<T> result, Action<IReturn<T>> action)
	{
		if (!result.Status && result.Severity == Severity.Critical) action(result);
		return result;
	}

	// ============================================================
	// SWITCH — 4-durumlu pattern match (Success, Warning, Error, Critical)
	// ============================================================

	public static TResult Switch<TResult>(
		this IReturn result,
		Func<IReturn, TResult> onSuccess,
		Func<IReturn, TResult> onWarning,
		Func<IReturn, TResult> onError,
		Func<IReturn, TResult> onCritical)
	{
		return result.Severity switch
		{
			Severity.Success => onSuccess(result),
			Severity.Warning => onWarning(result),
			Severity.Error => onError(result),
			Severity.Critical => onCritical(result),
			_ => onError(result)
		};
	}

	public static TResult Switch<T, TResult>(
		this IReturn<T> result,
		Func<T?, TResult> onSuccess,
		Func<IReturn<T>, TResult> onWarning,
		Func<IReturn<T>, TResult> onError,
		Func<IReturn<T>, TResult> onCritical)
	{
		return result.Severity switch
		{
			Severity.Success => onSuccess(result.Data),
			Severity.Warning => onWarning(result),
			Severity.Error => onError(result),
			Severity.Critical => onCritical(result),
			_ => onError(result)
		};
	}

	// ============================================================
	// TRY GET DATA — T bilinmeden veriyi okur
	// ============================================================

	private static readonly ConcurrentDictionary<Type, Func<IReturn, object?>?> _dataReaders = new();

	/// <summary>
	/// [TR] Sonuç IReturn&lt;T&gt; ise veriyi T bilinmeden okur ve true döner; veri null olabilir.
	/// IReturn&lt;T&gt; değişmez (invariant) olduğu için "is IReturn&lt;object&gt;" bu işi görmez.
	/// <para></para>
	/// [EN] When the result is an IReturn&lt;T&gt;, reads the data without knowing T and returns true; the data may be null.
	/// "is IReturn&lt;object&gt;" does not work for this because IReturn&lt;T&gt; is invariant.
	/// </summary>
	public static bool TryGetData(this IReturn result, out object? data)
	{
		var reader = _dataReaders.GetOrAdd(result.GetType(), CreateDataReader);
		data = reader?.Invoke(result);
		return reader is not null;
	}

	private static Func<IReturn, object?>? CreateDataReader(Type type)
	{
		var contract = type.GetInterfaces()
			.FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IReturn<>));
		if (contract is null)
			return null;

		return (Func<IReturn, object?>)typeof(ReturnExtensions)
			.GetMethod(nameof(ReadData), BindingFlags.NonPublic | BindingFlags.Static)!
			.MakeGenericMethod(contract.GenericTypeArguments)
			.CreateDelegate(typeof(Func<IReturn, object?>));
	}

	private static object? ReadData<T>(IReturn result) => ((IReturn<T>)result).Data;
}
