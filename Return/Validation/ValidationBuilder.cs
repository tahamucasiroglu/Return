using System;
using System.Collections.Generic;

namespace Return.Validation;

/// <summary>
/// [TR] T tipindeki nesneler icin akici (fluent) dogrulama kurali olusturucu.
/// RuleFor metodu ile zincirleme sekilde kurallar tanimlanir.
/// <para></para>
/// [EN] Fluent validation rule builder for objects of type T.
/// Define rules in a chain using the RuleFor method.
/// </summary>
public sealed class ValidationBuilder<T>
{
	private readonly List<IValidatorRule<T>> _rules = new();

	/// <summary>
	/// [TR] Yeni bir dogrulama kurali ekler. Zincirleme kullanim icin builder doner.
	/// <para></para>
	/// [EN] Adds a new validation rule. Returns builder for chaining.
	/// </summary>
	public ValidationBuilder<T> RuleFor(Func<T, bool> predicate, string errorMessage)
	{
		_rules.Add(new ValidatorRule<T>(predicate, errorMessage));
		return this;
	}

	/// <summary>
	/// [TR] Kosullu kural ekler. condition false ise kural eklenmez.
	/// <para></para>
	/// [EN] Adds a conditional rule. Rule is not added if condition is false.
	/// </summary>
	public ValidationBuilder<T> RuleFor(Func<T, bool> predicate, string errorMessage, bool condition)
	{
		if (condition)
			_rules.Add(new ValidatorRule<T>(predicate, errorMessage));
		return this;
	}

	/// <summary>
	/// [TR] Birden fazla kural ekler.
	/// <para></para>
	/// [EN] Adds multiple rules from another source.
	/// </summary>
	public ValidationBuilder<T> AddRules(IEnumerable<IValidatorRule<T>> rules)
	{
		_rules.AddRange(rules);
		return this;
	}

	internal IValidator<T> Build() => new InlineValidator<T>(_rules);

	internal List<IValidatorRule<T>> GetRules() => _rules;
}
