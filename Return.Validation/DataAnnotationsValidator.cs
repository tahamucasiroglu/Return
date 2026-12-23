using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;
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
public sealed class DataAnnotationsValidator<T> : IValidator<T>, IFailureSource<T>
{
	private readonly bool _recursive;

	/// <summary>
	/// [TR] Yalniz nesnenin kendi ozelliklerine bakan validator. Ic ice nesnelere, liste ogelerine ve
	/// record kurucu parametrelerindeki attribute'lara bakmaz.
	/// <para></para>
	/// [EN] Validator that checks only the object's own properties. It does not look at nested objects,
	/// list items or attributes on record constructor parameters.
	/// </summary>
	public DataAnnotationsValidator() : this(false)
	{
	}

	/// <summary>
	/// [TR] recursive true ise ic ice nesneler, koleksiyon ogeleri ve record kurucu parametreleri de dogrulanir;
	/// her hata iletisinin basina uyenin yolu yazilir ("Adresler[0].Sokak: ..."). Butun ozellikler okunacagi icin
	/// tembel yuklenen EF varliklarinda kullanmayin.
	/// <para></para>
	/// [EN] When recursive is true, nested objects, collection items and record constructor parameters are validated too
	/// and each error message starts with the member path ("Addresses[0].Street: ..."). Every property is read,
	/// so do not use it on lazily loaded EF entities.
	/// </summary>
	public DataAnnotationsValidator(bool recursive) => _recursive = recursive;

	/// <summary>
	/// [TR] Verilen nesneyi Data Annotations kurallarina gore dogrular.
	/// <para></para>
	/// [EN] Validates the given object using Data Annotations rules.
	/// </summary>
	public IReturn<T> Validate(T data) => Check(data)?.ToResult<T>() ?? new SuccessReturn<T>(data);

	ValidationFailure? IFailureSource<T>.Check(T data) => Check(data);

	private ValidationFailure? Check(T data)
	{
		if (data is null)
			return new ValidationFailure("Data cannot be null");

		try
		{
			return _recursive ? CheckGraph(data) : CheckTopLevel(data);
		}
		catch (RegexMatchTimeoutException ex)
		{
			return new ValidationFailure(ValidationFailure.DefaultMessage, ex);
		}
	}

	private static ValidationFailure? CheckTopLevel(object data)
	{
		var results = new List<ValidationResult>();
		if (Validator.TryValidateObject(data, new ValidationContext(data), results, validateAllProperties: true))
			return null;

		return ToFailure(results.Select(r => r.ErrorMessage).Where(m => !string.IsNullOrEmpty(m)).ToList());
	}

	private static ValidationFailure? CheckGraph(object data)
	{
		var errors = ObjectGraphValidator.Validate(data);
		return errors.Count == 0 ? null : ToFailure(errors);
	}

	private static ValidationFailure ToFailure(IReadOnlyCollection<string?> errors) =>
		new(errors.Count > 0 ? string.Join(" | ", errors) : ValidationFailure.DefaultMessage);
}
