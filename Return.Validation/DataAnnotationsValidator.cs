using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Return.Abstract;
using Return.Concrete;

namespace Return.Validation;

/// <summary>
/// [TR] System.ComponentModel.DataAnnotations kullanarak dogrulama yapan yerlesik validator.
/// Data annotation attribute'leri ile isaretlenmis nesneleri dogrular.
/// <para></para>
/// [EN] Built-in validator using System.ComponentModel.DataAnnotations.
/// Validates objects decorated with data annotation attributes.
/// </summary>
public sealed class DataAnnotationsValidator<T> : IValidator<T>
{
	/// <summary>
	/// [TR] Verilen nesneyi Data Annotations kurallarina gore dogrular.
	/// <para></para>
	/// [EN] Validates the given object using Data Annotations rules.
	/// </summary>
	public IReturn<T> Validate(T data)
	{
		if (data is null)
			return new ErrorReturn<T>(default(T), "Data cannot be null", null);

		var context = new ValidationContext(data);
		var results = new List<ValidationResult>();

		bool isValid = Validator.TryValidateObject(data, context, results, validateAllProperties: true);

		if (isValid)
			return new SuccessReturn<T>(data);

		List<string>? errors = null;
		foreach (var result in results)
		{
			if (!string.IsNullOrEmpty(result.ErrorMessage))
			{
				errors ??= new List<string>(results.Count);
				errors.Add(result.ErrorMessage);
			}
		}

		var combinedMessage = errors is not null ? string.Join(" | ", errors) : "Validation failed";
		return new ErrorReturn<T>(default(T), combinedMessage, null);
	}
}
