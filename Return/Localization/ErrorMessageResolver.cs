#pragma warning disable CS1591
namespace Return.Localization;

/// <summary>
/// [TR] Concrete type constructor'larında mesaj önceliğini yöneten yardımcı.
/// <para></para>
/// [EN] Helper that manages message precedence in concrete type constructors.
/// </summary>
internal static class ErrorMessageResolver
{
	/// <summary>
	/// [TR] Explicit mesaj varsa onu döner, yoksa error code'dan localization çözer.
	/// <para></para>
	/// [EN] Returns explicit message if provided, otherwise resolves from error code.
	/// </summary>
	internal static string? Resolve(string? explicitMessage, int? errorCode)
	{
		if (!string.IsNullOrEmpty(explicitMessage))
			return explicitMessage;

		if (errorCode.HasValue)
			return ReturnLocalization.Resolve(errorCode.Value);

		return null;
	}
}
