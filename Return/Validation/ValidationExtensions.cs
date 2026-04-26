using System;
using System.Collections.Generic;
using Return.Abstract;
using Return.Concrete;
using Return.Factory;

namespace Return.Validation;

/// <summary>
/// [TR] Dogrulama islemleri icin genisletme metotlari.
/// IReturn uzerinde zincirleme dogrulama yapmayi saglar.
/// <para></para>
/// [EN] Extension methods for validation operations.
/// Enables chaining validation on IReturn results.
/// </summary>
public static class ValidationExtensions
{
	/// <summary>
	/// [TR] Basarili bir sonucun verisini bir IValidator ile dogrular.
	/// Sonuc zaten hatali ise dogrulama atlanir.
	/// <para></para>
	/// [EN] Validates the data of a successful result using an IValidator.
	/// Skips validation if the result is already an error.
	/// </summary>
	public static IReturn<T> Validate<T>(this IReturn<T> result, IValidator<T> validator)
	{
		if (!result.Status)
			return result;
		return Result.Validate(result.Data!, validator);
	}

	/// <summary>
	/// [TR] Basarili bir sonucun verisini akici kurallarla dogrular.
	/// Sonuc zaten hatali ise dogrulama atlanir.
	/// <para></para>
	/// [EN] Validates the data of a successful result with fluent rules.
	/// Skips validation if the result is already an error.
	/// </summary>
	public static IReturn<T> Validate<T>(this IReturn<T> result, Action<ValidationBuilder<T>> configure)
	{
		if (!result.Status)
			return result;
		return Result.Validate(result.Data!, configure);
	}

	/// <summary>
	/// [TR] Basarili bir sonucun veri listesindeki her ogeyi dogrular.
	/// Sonuc zaten hatali ise dogrulama atlanir.
	/// <para></para>
	/// [EN] Validates each item in the data list of a successful result.
	/// Skips validation if the result is already an error.
	/// </summary>
	public static IReturn<ListValidationResult<T>> ValidateList<T>(this IReturn<List<T>> result, Action<ValidationBuilder<T>> configure)
	{
		if (!result.Status)
		{
			return new ErrorReturn<ListValidationResult<T>>(
				new ListValidationResult<T>(), result.Message, result.Exception);
		}
		return Result.ValidateList(result.Data, configure);
	}

	/// <summary>
	/// [TR] Basarili bir sonucun veri listesindeki her ogeyi bir IValidator ile dogrular.
	/// <para></para>
	/// [EN] Validates each item in the data list using an IValidator.
	/// </summary>
	public static IReturn<ListValidationResult<T>> ValidateList<T>(this IReturn<List<T>> result, IValidator<T> validator)
	{
		if (!result.Status)
		{
			return new ErrorReturn<ListValidationResult<T>>(
				new ListValidationResult<T>(), result.Message, result.Exception);
		}
		return Result.ValidateList(result.Data, validator);
	}
}
