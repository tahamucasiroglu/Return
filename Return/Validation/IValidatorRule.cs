namespace Return.Validation;

/// <summary>
/// [TR] Tek bir dogrulama kuralini temsil eden interface.
/// Kural saglanmazsa hata mesaji dondurulur.
/// <para></para>
/// [EN] Interface representing a single validation rule.
/// Returns an error message when the rule is not satisfied.
/// </summary>
public interface IValidatorRule<T>
{
	/// <summary>
	/// [TR] Kuralin hata mesaji.
	/// <para></para>
	/// [EN] The error message for this rule.
	/// </summary>
	string ErrorMessage { get; }

	/// <summary>
	/// [TR] Verilen nesne uzerinde kurali kontrol eder.
	/// true donerse kural saglanmistir.
	/// <para></para>
	/// [EN] Checks the rule against the given object.
	/// Returns true if the rule is satisfied.
	/// </summary>
	bool IsValid(T data);
}
