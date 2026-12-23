using System;
using System.Collections.Generic;
using System.Linq;
using Return.Abstract;
using Return.Concrete;

namespace Return.Validation;

/// <summary>
/// [TR] Dogrulama islemleri icin statik fabrika metotlari.
/// Return.Validation paketinin ana giris noktasi.
/// <para></para>
/// [EN] Static factory methods for validation operations.
/// Main entry point for the Return.Validation package.
/// </summary>
public static class Validation
{
	// ============================================================
	// TEKIL NESNE DOGRULAMA
	// ============================================================

	/// <summary>
	/// [TR] Verilen veriyi bir IValidator ile dogrular.
	/// <para></para>
	/// [EN] Validates the given data using an IValidator.
	/// </summary>
	public static IReturn<T> Validate<T>(T data, IValidator<T> validator)
	{
		if (validator is null)
			throw new ArgumentNullException(nameof(validator));
		return validator.Validate(data);
	}

	/// <summary>
	/// [TR] Verilen veriyi akici (fluent) kurallarla dogrular.
	/// <para></para>
	/// [EN] Validates the given data with inline fluent rules.
	/// </summary>
	public static IReturn<T> Validate<T>(T data, Action<ValidationBuilder<T>> configure)
	{
		if (configure is null)
			throw new ArgumentNullException(nameof(configure));
		var builder = new ValidationBuilder<T>();
		configure(builder);
		return builder.Build().Validate(data);
	}

	/// <summary>
	/// [TR] Verilen veriyi Data Annotations ile dogrular.
	/// <para></para>
	/// [EN] Validates the given data using Data Annotations.
	/// </summary>
	public static IReturn<T> Validate<T>(T data) => new DataAnnotationsValidator<T>().Validate(data);

	// ============================================================
	// LISTE DOGRULAMA
	// ============================================================

	/// <summary>
	/// [TR] Listedeki her ogeyi ayri ayri dogrular. Gecerli ve gecersiz ogeleri ayirir.
	/// ReturnHooks'a yalniz toplu sonuc bildirilir; kendi yazdiginiz IValidator'un urettigi sonuclar ayrica bildirilir.
	/// <para></para>
	/// [EN] Validates each item in the list separately. Separates valid and invalid items.
	/// Only the summary is reported to ReturnHooks; results created by your own IValidator are reported as well.
	/// </summary>
	public static IReturn<ListValidationResult<T>> ValidateList<T>(IEnumerable<T>? items, IValidator<T> validator)
	{
		if (validator is null)
			throw new ArgumentNullException(nameof(validator));

		if (items is null)
			return new SuccessReturn<ListValidationResult<T>>(new ListValidationResult<T>());

		var itemList = items as IList<T> ?? items.ToList();
		var validItems = new List<T>(itemList.Count);
		var invalidItems = new List<InvalidItem<T>>();
		Exception? firstException = null;

		foreach (var item in itemList)
		{
			var failure = Check(item, validator);
			if (failure is null)
			{
				validItems.Add(item);
				continue;
			}

			invalidItems.Add(new InvalidItem<T>(item, failure.Message));
			firstException ??= failure.Exception;
		}

		return CreateListResult(validItems, invalidItems, firstException);
	}

	private static ValidationFailure? Check<T>(T item, IValidator<T> validator)
	{
		if (validator is IFailureSource<T> source)
			return source.Check(item);

		var result = validator.Validate(item);
		return result.Status ? null : new ValidationFailure(result.Message ?? ValidationFailure.DefaultMessage, result.Exception);
	}

	private static IReturn<ListValidationResult<T>> CreateListResult<T>(List<T> validItems, List<InvalidItem<T>> invalidItems, Exception? firstException = null)
	{
		var result = new ListValidationResult<T> { ValidItems = validItems, InvalidItems = invalidItems };
		if (result.AllValid)
			return new SuccessReturn<ListValidationResult<T>>(result);

		return new ValidationFailure(string.Join(" | ", invalidItems.Select(i => i.Errors)), firstException).ToResult(result);
	}

	/// <summary>
	/// [TR] Listedeki her ogeyi akici kurallarla dogrular.
	/// <para></para>
	/// [EN] Validates each item in the list with inline fluent rules.
	/// </summary>
	public static IReturn<ListValidationResult<T>> ValidateList<T>(IEnumerable<T>? items, Action<ValidationBuilder<T>> configure)
	{
		if (configure is null)
			throw new ArgumentNullException(nameof(configure));
		var builder = new ValidationBuilder<T>();
		configure(builder);
		return ValidateList(items, builder.Build());
	}

	/// <summary>
	/// [TR] Listedeki her ogeyi Data Annotations ile dogrular.
	/// <para></para>
	/// [EN] Validates each item in the list using Data Annotations.
	/// </summary>
	public static IReturn<ListValidationResult<T>> ValidateList<T>(IEnumerable<T>? items)
		=> ValidateList(items, new DataAnnotationsValidator<T>());

	// ============================================================
	// ENUM DOGRULAMA
	// ============================================================

	/// <summary>
	/// [TR] Enum degerinin tanimli olup olmadigini kontrol eder. [Flags] enum'da tanimli uyelerin birlesimi de gecerlidir.
	/// <para></para>
	/// [EN] Checks if the enum value is defined. For a [Flags] enum a combination of defined members is valid too.
	/// </summary>
	public static IReturn<TEnum> ValidateEnum<TEnum>(TEnum value) where TEnum : struct, Enum
	{
		if (EnumValidator.IsValid(value))
			return new SuccessReturn<TEnum>(value);

		return new ValidationFailure($"Enum value '{value}' is not defined in {typeof(TEnum).Name}").ToResult<TEnum>();
	}

	/// <summary>
	/// [TR] Enum listesindeki her degerin tanimli olup olmadigini kontrol eder. [Flags] enum'da tanimli uyelerin birlesimi de gecerlidir.
	/// <para></para>
	/// [EN] Checks if each value in the enum list is defined. For a [Flags] enum a combination of defined members is valid too.
	/// </summary>
	public static IReturn<ListValidationResult<TEnum>> ValidateEnumList<TEnum>(IEnumerable<TEnum>? values) where TEnum : struct, Enum
	{
		if (values is null)
			return new SuccessReturn<ListValidationResult<TEnum>>(new ListValidationResult<TEnum>());

		var valueList = values as IList<TEnum> ?? values.ToList();
		var validItems = new List<TEnum>(valueList.Count);
		var invalidItems = new List<InvalidItem<TEnum>>();

		foreach (var value in valueList)
		{
			if (EnumValidator.IsValid(value))
				validItems.Add(value);
			else
				invalidItems.Add(new InvalidItem<TEnum>(value, $"'{value}' is not defined in {typeof(TEnum).Name}"));
		}

		return CreateListResult(validItems, invalidItems);
	}
}
