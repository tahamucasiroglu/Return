using System;
using System.Collections.Generic;
using Return.Abstract;
using Return.Base;
using Return.Extensions;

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
	/// Sonuc zaten hatali ise dogrulama atlanir. Dogrulama gecerse ozgun sonuc doner.
	/// <para></para>
	/// [EN] Validates the data of a successful result using an IValidator.
	/// Skips validation if the result is already an error. Returns the original result when validation passes.
	/// </summary>
	public static IReturn<T> Validate<T>(this IReturn<T> result, IValidator<T> validator)
	{
		if (!result.Status)
			return result;
		return KeepOriginal(result, Validation.Validate(result.Data!, validator));
	}

	/// <summary>
	/// [TR] Basarili bir sonucun verisini akici kurallarla dogrular.
	/// Sonuc zaten hatali ise dogrulama atlanir. Dogrulama gecerse ozgun sonuc doner.
	/// <para></para>
	/// [EN] Validates the data of a successful result with fluent rules.
	/// Skips validation if the result is already an error. Returns the original result when validation passes.
	/// </summary>
	public static IReturn<T> Validate<T>(this IReturn<T> result, Action<ValidationBuilder<T>> configure)
	{
		if (!result.Status)
			return result;
		return KeepOriginal(result, Validation.Validate(result.Data!, configure));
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
			return CarryFailure(result);
		return Validation.ValidateList(result.Data, configure);
	}

	/// <summary>
	/// [TR] Basarili bir sonucun veri listesindeki her ogeyi bir IValidator ile dogrular.
	/// <para></para>
	/// [EN] Validates each item in the data list using an IValidator.
	/// </summary>
	public static IReturn<ListValidationResult<T>> ValidateList<T>(this IReturn<List<T>> result, IValidator<T> validator)
	{
		if (!result.Status)
			return CarryFailure(result);
		return Validation.ValidateList(result.Data, validator);
	}

	// Dogrulama bir sey degistirmediyse ozgun sonuc doner; uyari duzeyi, ileti ve baglam boylece korunur.
	// Veriyi donusturen ya da kendisi uyari ureten validator'un sonucuna dokunulmaz.
	private static IReturn<T> KeepOriginal<T>(IReturn<T> original, IReturn<T> validated)
	{
		var isPlainSuccess = validated is
		{
			Status: true, Severity: Severity.Success, Message: null, Exception: null, ErrorCode: null, Context: null
		};
		return isPlainSuccess && IsSameData(original.Data, validated.Data) ? original : validated;
	}

	private static bool IsSameData<T>(T? left, T? right) => typeof(T).IsValueType
		? EqualityComparer<T?>.Default.Equals(left, right)
		: ReferenceEquals(left, right);

	// Hata kodunu, Critical duzeyini ve baglami tasir; Data 2.0'daki gibi bos bir listedir.
	private static IReturn<ListValidationResult<T>> CarryFailure<T>(IReturn<List<T>> source)
	{
		var failure = source.Map(_ => new ListValidationResult<T>());
		return failure is Return<ListValidationResult<T>> record ? record with { Data = new() } : failure;
	}
}
