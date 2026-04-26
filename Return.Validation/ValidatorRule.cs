using System;

namespace Return.Validation;

/// <summary>
/// [TR] IValidatorRule T nin yerlesik uygulamasi.
/// Bir predicate ve hata mesaji ile tek bir kural tanimlar.
/// <para></para>
/// [EN] Built-in implementation of IValidatorRule T.
/// Defines a single rule with a predicate and error message.
/// </summary>
public sealed record ValidatorRule<T> : IValidatorRule<T>
{
	private readonly Func<T, bool> _predicate;

	/// <summary>
	/// [TR] Kuralin hata mesaji.
	/// <para></para>
	/// [EN] The error message for this rule.
	/// </summary>
	public string ErrorMessage { get; }

	/// <summary>
	/// [TR] Yeni bir kural olusturur.
	/// <para></para>
	/// [EN] Creates a new rule.
	/// </summary>
	public ValidatorRule(Func<T, bool> predicate, string errorMessage)
	{
		_predicate = predicate ?? throw new ArgumentNullException(nameof(predicate));
		ErrorMessage = errorMessage ?? throw new ArgumentNullException(nameof(errorMessage));
	}

	/// <summary>
	/// [TR] Verilen nesne uzerinde kurali kontrol eder.
	/// <para></para>
	/// [EN] Checks the rule against the given object.
	/// </summary>
	public bool IsValid(T data) => _predicate(data);
}
