using System;
using System.Collections.Generic;
using System.Linq;
using Return.Abstract;
using Return.Concrete;
using Return.Validation;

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

		// ============================================================
		// VALIDATE — TEKIL NESNE DOGRULAMA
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
		// VALIDATE LIST — LISTE DOGRULAMA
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
				var combined = invalidItems.Count > 0
					? string.Join(" | ", invalidItems.Select(i => i.Errors))
					: "Validation failed";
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
		// VALIDATE ENUM — ENUM DOGRULAMA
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

			return new ErrorReturn<TEnum>(default, $"Enum value '{value}' is not defined in {typeof(TEnum).Name}", null);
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
