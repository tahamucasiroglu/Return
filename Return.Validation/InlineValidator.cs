using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Return.Abstract;
using Return.Concrete;

namespace Return.Validation;

/// <summary>
/// [TR] Kural koleksiyonu ile calisan yerlesik validator.
/// Tum kurallar degerlendirilir ve basarisiz olanlar " | " ile birlestirilir.
/// <para></para>
/// [EN] Built-in validator that works with a collection of rules.
/// All rules are evaluated and failures are joined with " | ".
/// </summary>
public sealed class InlineValidator<T> : IValidator<T>, IFailureSource<T>
{
	private readonly List<IValidatorRule<T>> _rules;

	/// <summary>
	/// [TR] Kurallar koleksiyonu ile yeni bir InlineValidator olusturur.
	/// <para></para>
	/// [EN] Creates a new InlineValidator with a collection of rules.
	/// </summary>
	public InlineValidator(IEnumerable<IValidatorRule<T>> rules)
	{
		_rules = new List<IValidatorRule<T>>(rules);
	}

	/// <summary>
	/// [TR] Verilen nesneyi tum kurallara gore dogrular. Null uye ya da regex zaman asimi yuzunden
	/// istisna firlatan kural saglanmamis sayilir ve ilk istisna sonuca eklenir; diger istisnalar firlar.
	/// <para></para>
	/// [EN] Validates the given object against all rules. A rule that throws because of a null member or a regex
	/// timeout counts as failed and the first such exception is attached to the result; other exceptions are thrown.
	/// </summary>
	public IReturn<T> Validate(T data) => Check(data)?.ToResult<T>() ?? new SuccessReturn<T>(data);

	ValidationFailure? IFailureSource<T>.Check(T data) => Check(data);

	private ValidationFailure? Check(T data)
	{
		List<string>? errors = null;
		Exception? firstException = null;

		foreach (var rule in _rules)
		{
			if (IsSatisfied(rule, data, ref firstException))
				continue;

			errors ??= new List<string>(_rules.Count);
			errors.Add(rule.ErrorMessage);
		}

		return errors is null ? null : new ValidationFailure(string.Join(" | ", errors), firstException);
	}

	private static bool IsSatisfied(IValidatorRule<T> rule, T data, ref Exception? firstException)
	{
		try
		{
			return rule.IsValid(data);
		}
		catch (Exception ex) when (ex is NullReferenceException or ArgumentNullException or RegexMatchTimeoutException)
		{
			firstException ??= ex;
			return false;
		}
	}
}
