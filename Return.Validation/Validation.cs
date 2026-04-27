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
	/// <para></para>
	/// [EN] Validates each item in the list separately. Separates valid and invalid items.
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

		foreach (var item in itemList)
		{
			var result = validator.Validate(item);
			if (result.Status)
				validItems.Add(item);
			else
				invalidItems.Add(new InvalidItem<T>(item, result.Message ?? "Validation failed"));
		}

		var validationResult = new ListValidationResult<T>
		{
			ValidItems = validItems,
			InvalidItems = invalidItems
		};

		if (invalidItems.Count > 0)
		{
			var combined = string.Join(" | ", invalidItems.Select(i => i.Errors));
			return new ErrorReturn<ListValidationResult<T>>(validationResult, combined, null);
		}

		return new SuccessReturn<ListValidationResult<T>>(validationResult);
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
	/// [TR] Enum degerinin tanimli olup olmadigini kontrol eder.
	/// <para></para>
	/// [EN] Checks if the enum value is defined.
	/// </summary>
	public static IReturn<TEnum> ValidateEnum<TEnum>(TEnum value) where TEnum : struct, Enum
	{
		if (EnumValidator.IsDefined(value))
			return new SuccessReturn<TEnum>(value);

		return new ErrorReturn<TEnum>(default(TEnum), $"Enum value '{value}' is not defined in {typeof(TEnum).Name}", null);
	}

	/// <summary>
	/// [TR] Enum listesindeki her degerin tanimli olup olmadigini kontrol eder.
	/// <para></para>
	/// [EN] Checks if each value in the enum list is defined.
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
			if (EnumValidator.IsDefined(value))
				validItems.Add(value);
			else
				invalidItems.Add(new InvalidItem<TEnum>(value, $"'{value}' is not defined in {typeof(TEnum).Name}"));
		}

		var result = new ListValidationResult<TEnum>
		{
			ValidItems = validItems,
			InvalidItems = invalidItems
		};

		if (invalidItems.Count > 0)
		{
			var combined = string.Join(" | ", invalidItems.Select(i => i.Errors));
			return new ErrorReturn<ListValidationResult<TEnum>>(result, combined, null);
		}

		return new SuccessReturn<ListValidationResult<TEnum>>(result);
	}
}
