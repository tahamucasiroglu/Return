#pragma warning disable CS1591
namespace Return.Logging;

/// <summary>
/// [TR] Hazır log format kalıpları. Özel kalıp da girilebilir.
/// <para></para>
/// [EN] Pre-built log format templates. Custom templates can also be provided.
/// </summary>
public static class LogTemplate
{
	/// <summary>
	/// [TR] Sadece seviye ve mesaj. Örnek: [Error] Kullanıcı bulunamadı
	/// <para></para>
	/// [EN] Level and message only. Example: [Error] User not found
	/// </summary>
	public const string Minimal = "[{Level}] {Message}";

	/// <summary>
	/// [TR] Tarih, seviye, tip ve mesaj. Örnek: [2026-04-25 22:45:00] [Error] ErrorReturn: Kullanıcı bulunamadı
	/// <para></para>
	/// [EN] Date, level, type and message. Example: [2026-04-25 22:45:00] [Error] ErrorReturn: User not found
	/// </summary>
	public const string Default = "[{Timestamp:yyyy-MM-dd HH:mm:ss}] [{Level}] {Type}: {Message}";

	/// <summary>
	/// [TR] Detaylı format. Status, Severity, Exception dahil.
	/// <para></para>
	/// [EN] Detailed format. Includes Status, Severity, Exception.
	/// </summary>
	public const string Detailed = "[{Timestamp:yyyy-MM-dd HH:mm:ss}] [{Level}] Return Result | Status: {Status} | Severity: {Severity} | Type: {Type} | Message: {Message} | Exception: {Exception}";

	/// <summary>
	/// [TR] Kompakt format. Saat, seviye, tip, mesaj.
	/// <para></para>
	/// [EN] Compact format. Time, level, type, message.
	/// </summary>
	public const string Compact = "{Timestamp:HH:mm:ss} | {Level,-8} | {Type} | {Message}";
}
