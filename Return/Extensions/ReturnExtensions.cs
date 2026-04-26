using System;
using Return.Abstract;

namespace Return.Extensions;

/// <summary>
/// [TR] IReturn ve IReturn&lt;T&gt; için genişletme metotları.
/// Match, OnSuccess, OnError, IsSuccess, IsError, GetDataOrDefault içerir.
/// <para></para>
/// [EN] Extension methods for IReturn and IReturn&lt;T&gt;.
/// Includes Match, OnSuccess, OnError, IsSuccess, IsError, GetDataOrDefault.
/// </summary>
public static class ReturnExtensions
{
	/// <summary>
	/// [TR] Sonucun başarılı olup olmadığını döner (Status == true).
	/// <para></para>
	/// [EN] Returns whether the result is successful (Status == true).
	/// </summary>
	public static bool IsSuccess(this IReturn result) => result.Status;

	/// <summary>
	/// [TR] Sonucun hata olup olmadığını döner (Status == false).
	/// <para></para>
	/// [EN] Returns whether the result is an error (Status == false).
	/// </summary>
	public static bool IsError(this IReturn result) => !result.Status;

	/// <summary>
	/// [TR] Data'yı döner; null ise varsayılan değeri döner.
	/// <para></para>
	/// [EN] Returns the data, or a default value if null.
	/// </summary>
	/// <typeparam name="T">
	/// [TR] Data tipi.
	/// <para></para>
	/// [EN] The type of the data.
	/// </typeparam>
	/// <param name="result">
	/// [TR] Sonuç nesnesi.
	/// <para></para>
	/// [EN] The result instance.
	/// </param>
	/// <param name="defaultValue">
	/// [TR] Data null olduğunda döndürülecek varsayılan değer.
	/// <para></para>
	/// [EN] The default value to return when Data is null.
	/// </param>
	public static T? GetDataOrDefault<T>(this IReturn<T> result, T? defaultValue = default) =>
		result.IsDataNull ? defaultValue : result.Data;

	/// <summary>
	/// [TR] Sonuç başarılı ise <paramref name="onSuccess"/>, hatalı ise <paramref name="onError"/> fonksiyonunu çalıştırır.
	/// <para></para>
	/// [EN] Executes <paramref name="onSuccess"/> if the result is successful, otherwise <paramref name="onError"/>.
	/// </summary>
	/// <typeparam name="TResult">
	/// [TR] Match dönüş tipi.
	/// <para></para>
	/// [EN] The return type of the match functions.
	/// </typeparam>
	/// <param name="result">
	/// [TR] Sonuç nesnesi.
	/// <para></para>
	/// [EN] The result instance.
	/// </param>
	/// <param name="onSuccess">
	/// [TR] Başarılı durumda çalışacak fonksiyon.
	/// <para></para>
	/// [EN] Function to execute on success.
	/// </param>
	/// <param name="onError">
	/// [TR] Hata durumunda çalışacak fonksiyon.
	/// <para></para>
	/// [EN] Function to execute on error.
	/// </param>
	public static TResult Match<TResult>(
		this IReturn result,
		Func<IReturn, TResult> onSuccess,
		Func<IReturn, TResult> onError) =>
		result.Status ? onSuccess(result) : onError(result);

	/// <summary>
	/// [TR] Sonuç başarılı ise <paramref name="onSuccess"/>, hatalı ise <paramref name="onError"/> fonksiyonunu çalıştırır.
	/// Data tipi belirtilmiş sonuçlar için overload.
	/// <para></para>
	/// [EN] Executes <paramref name="onSuccess"/> if the result is successful, otherwise <paramref name="onError"/>.
	/// Overload for typed results.
	/// </summary>
	/// <typeparam name="T">
	/// [TR] Data tipi.
	/// <para></para>
	/// [EN] The type of the data.
	/// </typeparam>
	/// <typeparam name="TResult">
	/// [TR] Match dönüş tipi.
	/// <para></para>
	/// [EN] The return type of the match functions.
	/// </typeparam>
	/// <param name="result">
	/// [TR] Sonuç nesnesi.
	/// <para></para>
	/// [EN] The result instance.
	/// </param>
	/// <param name="onSuccess">
	/// [TR] Başarılı durumda çalışacak fonksiyon. Data parametresi alır.
	/// <para></para>
	/// [EN] Function to execute on success. Receives the data parameter.
	/// </param>
	/// <param name="onError">
	/// [TR] Hata durumunda çalışacak fonksiyon.
	/// <para></para>
	/// [EN] Function to execute on error.
	/// </param>
	public static TResult Match<T, TResult>(
		this IReturn<T> result,
		Func<T?, TResult> onSuccess,
		Func<IReturn<T>, TResult> onError) =>
		result.Status ? onSuccess(result.Data) : onError(result);

	/// <summary>
	/// [TR] Sonuç başarılı ise <paramref name="action"/> aksiyonunu çalıştırır.
	/// <para></para>
	/// [EN] Executes <paramref name="action"/> if the result is successful.
	/// </summary>
	/// <param name="result">
	/// [TR] Sonuç nesnesi.
	/// <para></para>
	/// [EN] The result instance.
	/// </param>
	/// <param name="action">
	/// [TR] Başarılı durumda çalışacak aksiyon.
	/// <para></para>
	/// [EN] Action to execute on success.
	/// </param>
	public static IReturn OnSuccess(this IReturn result, Action<IReturn> action)
	{
		if (result.Status) action(result);
		return result;
	}

	/// <summary>
	/// [TR] Sonuç başarılı ise <paramref name="action"/> aksiyonunu çalıştırır. Data parametresi alır.
	/// <para></para>
	/// [EN] Executes <paramref name="action"/> if the result is successful. Receives the data parameter.
	/// </summary>
	/// <typeparam name="T">
	/// [TR] Data tipi.
	/// <para></para>
	/// [EN] The type of the data.
	/// </typeparam>
	/// <param name="result">
	/// [TR] Sonuç nesnesi.
	/// <para></para>
	/// [EN] The result instance.
	/// </param>
	/// <param name="action">
	/// [TR] Başarılı durumda çalışacak aksiyon. Data parametresi alır.
	/// <para></para>
	/// [EN] Action to execute on success. Receives the data parameter.
	/// </param>
	public static IReturn<T> OnSuccess<T>(this IReturn<T> result, Action<T?> action)
	{
		if (result.Status) action(result.Data);
		return result;
	}

	/// <summary>
	/// [TR] Sonuç hatalı ise <paramref name="action"/> aksiyonunu çalıştırır.
	/// <para></para>
	/// [EN] Executes <paramref name="action"/> if the result is an error.
	/// </summary>
	/// <param name="result">
	/// [TR] Sonuç nesnesi.
	/// <para></para>
	/// [EN] The result instance.
	/// </param>
	/// <param name="action">
	/// [TR] Hata durumunda çalışacak aksiyon.
	/// <para></para>
	/// [EN] Action to execute on error.
	/// </param>
	public static IReturn OnError(this IReturn result, Action<IReturn> action)
	{
		if (!result.Status) action(result);
		return result;
	}

	/// <summary>
	/// [TR] Sonuç hatalı ise <paramref name="action"/> aksiyonunu çalıştırır. Data parametresi alır.
	/// <para></para>
	/// [EN] Executes <paramref name="action"/> if the result is an error. Receives the result parameter.
	/// </summary>
	/// <typeparam name="T">
	/// [TR] Data tipi.
	/// <para></para>
	/// [EN] The type of the data.
	/// </typeparam>
	/// <param name="result">
	/// [TR] Sonuç nesnesi.
	/// <para></para>
	/// [EN] The result instance.
	/// </param>
	/// <param name="action">
	/// [TR] Hata durumunda çalışacak aksiyon.
	/// <para></para>
	/// [EN] Action to execute on error.
	/// </param>
	public static IReturn<T> OnError<T>(this IReturn<T> result, Action<IReturn<T>> action)
	{
		if (!result.Status) action(result);
		return result;
	}
}
