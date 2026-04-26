#pragma warning disable CS1591
using Microsoft.Extensions.Logging;
using Return.Abstract;

namespace Return.Logging;

/// <summary>
/// [TR] Return loglama arayüzü. Kendi logger implementasyonunuzu yazabilirsiniz.
/// <para></para>
/// [EN] Return logging interface. You can write your own logger implementation.
/// </summary>
public interface IReturnLogger
{
	/// <summary>
	/// [TR] Return nesnesini loglar.
	/// <para></para>
	/// [EN] Logs the Return object.
	/// </summary>
	void Log(IReturn result);

	/// <summary>
	/// [TR] Return nesnesini özel mesaj ve seviye ile loglar (manuel loglama).
	/// <para></para>
	/// [EN] Logs the Return object with custom message and level (manual logging).
	/// </summary>
	void Log(IReturn result, string? customMessage, LogLevel? level, LogLanguage? language, string? template);
}
