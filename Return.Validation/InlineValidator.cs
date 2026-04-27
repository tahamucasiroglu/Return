using System.Collections.Generic;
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
public sealed class InlineValidator<T> : IValidator<T>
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
	/// [TR] Verilen nesneyi tum kurallara gore dogrular.
	/// <para></para>
	/// [EN] Validates the given object against all rules.
	/// </summary>
	public IReturn<T> Validate(T data)
	{
		if (_rules.Count == 0)
			return new SuccessReturn<T>(data);

		List<string>? errors = null;

		foreach (var rule in _rules)
		{
			if (!rule.IsValid(data))
			{
				errors ??= new List<string>(_rules.Count);
				errors.Add(rule.ErrorMessage);
			}
		}

		if (errors is null)
			return new SuccessReturn<T>(data);

		return new ErrorReturn<T>(default(T), string.Join(" | ", errors), null);
	}
}
