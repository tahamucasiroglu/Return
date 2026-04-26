#pragma warning disable CS1591
using System;
using Return.Abstract;

namespace Return.Logging;

/// <summary>
/// [TR] Severity seviyesine göre TR/EN hazır log mesajları üretir.
/// <para></para>
/// [EN] Produces pre-built TR/EN log messages based on severity level.
/// </summary>
public static class LogMessageProvider
{
	/// <summary>
	/// [TR] Severity ve dil seçeneğine göre hazır mesaj döner.
	/// <para></para>
	/// [EN] Returns a pre-built message based on severity and language.
	/// </summary>
	public static string GetMessage(IReturn result, LogLanguage language)
	{
		var msg = result.Message ?? string.Empty;
		return result.Severity switch
		{
			Severity.Success => language == LogLanguage.Turkish
				? $"Return işlemi başarıyla tamamlandı. Tip: {result.GetType().Name}"
				: $"Return operation completed successfully. Type: {result.GetType().Name}",

			Severity.Warning => language == LogLanguage.Turkish
				? $"Return işlemi uyarı ile tamamlandı. Tip: {result.GetType().Name}, Mesaj: {msg}"
				: $"Return operation completed with warning. Type: {result.GetType().Name}, Message: {msg}",

			Severity.Error => language == LogLanguage.Turkish
				? $"Return işlemi başarısız oldu. Tip: {result.GetType().Name}, Mesaj: {msg}"
				: $"Return operation failed. Type: {result.GetType().Name}, Message: {msg}",

			Severity.Critical => language == LogLanguage.Turkish
				? $"KRİTİK: Return işlemi ciddi bir hatayla karşılaştı. Tip: {result.GetType().Name}, Mesaj: {msg}"
				: $"CRITICAL: Return operation encountered a severe failure. Type: {result.GetType().Name}, Message: {msg}",

			_ => msg
		};
	}
}
