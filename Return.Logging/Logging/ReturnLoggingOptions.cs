#pragma warning disable CS1591
using System;
using Microsoft.Extensions.Logging;
using Return.Abstract;

namespace Return.Logging;

/// <summary>
/// [TR] Return loglama yapılandırma seçenekleri.
/// Program.cs içinde services.AddReturnLogging(options => { ... }) ile ayarlanır.
/// <para></para>
/// [EN] Return logging configuration options.
/// Configured via services.AddReturnLogging(options => { ... }) in Program.cs.
/// </summary>
public class ReturnLoggingOptions
{
	/// <summary>
	/// [TR] Otomatik loglamayı açar/kapar. Kapalıysa sadece manuel .Log() çalışır.
	/// <para></para>
	/// [EN] Enables/disables automatic logging. When disabled, only manual .Log() works.
	/// </summary>
	public bool EnableAutoLogging { get; set; } = true;

	/// <summary>
	/// [TR] Otomatik loglanacak minimum severity seviyesi.
	/// Warning = Warning+Error+Critical loglanır.
	/// Error = Error+Critical loglanır.
	/// Critical = Sadece Critical loglanır.
	/// Success = Her şey loglanır.
	/// <para></para>
	/// [EN] Minimum severity level for automatic logging.
	/// Warning = Warning+Error+Critical logged.
	/// Error = Error+Critical logged.
	/// Critical = Only Critical logged.
	/// Success = Everything logged.
	/// </summary>
	public Severity AutoLogMinSeverity { get; set; } = Severity.Error;

	/// <summary>
	/// [TR] Log mesajlarının dili. Varsayılan İngilizce.
	/// <para></para>
	/// [EN] Language for log messages. Default is English.
	/// </summary>
	public LogLanguage Language { get; set; } = LogLanguage.English;

	/// <summary>
	/// [TR] Log format kalıbı. Hazır LogTemplate sabitleri veya özel string.
	/// Yer tutucular: Timestamp, Level, Severity, Status, Type, Message, Exception, ErrorCode, TraceId, Data.
	/// Hizalama ({Level,-8}) ve tarih biçimi ({Timestamp:HH:mm}) verilebilir.
	/// <para></para>
	/// [EN] Log format template. Use LogTemplate constants or custom string.
	/// Placeholders: Timestamp, Level, Severity, Status, Type, Message, Exception, ErrorCode, TraceId, Data.
	/// Alignment ({Level,-8}) and a date format ({Timestamp:HH:mm}) are supported.
	/// </summary>
	public string Template { get; set; } = LogTemplate.Default;

	/// <summary>
	/// [TR] Data'yı log mesajına dahil et. Yalnız kalıpta {Data} varsa etkilidir; hazır kalıplarda yoktur.
	/// Data.ToString() olduğu gibi yazılır, kişisel veri loga geçebilir.
	/// <para></para>
	/// [EN] Include Data in log message. Only has an effect when the template contains {Data}; the built-in ones do not.
	/// Data.ToString() is written as is, so personal data may end up in the log.
	/// </summary>
	public bool IncludeData { get; set; } = false;

	/// <summary>
	/// [TR] Exception detayını log mesajına dahil et. Kalıpta {Exception} yoksa türü ve iletisi satır sonuna eklenir.
	/// <para></para>
	/// [EN] Include exception details in log message. When the template has no {Exception}, its type and message are appended.
	/// </summary>
	public bool IncludeException { get; set; } = true;

	/// <summary>
	/// [TR] Exception stack trace'i dahil et. Kalıpta {Exception} yoksa exception nesnesi ILogger'a verilir.
	/// <para></para>
	/// [EN] Include exception stack trace. When the template has no {Exception}, the exception object is passed to ILogger.
	/// </summary>
	public bool IncludeStackTrace { get; set; } = false;

	/// <summary>
	/// [TR] Özel filtre. Sadece true dönen sonuçlar loglanır.
	/// <para></para>
	/// [EN] Custom filter. Only results returning true are logged.
	/// </summary>
	public Func<IReturn, bool>? Filter { get; set; }

	/// <summary>
	/// [TR] Async loglama kullanılsın mı? Açık ise arka planda Channel ile async loglar.
	/// Kapalı ise sync loglar (constructor'da bloklama olabilir).
	/// <para></para>
	/// [EN] Use async logging? When enabled, logs asynchronously via a background Channel.
	/// When disabled, logs synchronously (may block in constructor).
	/// </summary>
	public bool EnableAsyncLogging { get; set; } = true;

	/// <summary>
	/// [TR] Severity seviyesini LogLevel'a dönüştürür. Override edilebilir.
	/// <para></para>
	/// [EN] Maps Severity to LogLevel. Can be overridden.
	/// </summary>
	public Func<Severity, LogLevel> SeverityToLogLevel { get; set; } = DefaultSeverityMapping;

	private static LogLevel DefaultSeverityMapping(Severity severity) => severity switch
	{
		Severity.Success => LogLevel.Information,
		Severity.Warning => LogLevel.Warning,
		Severity.Error => LogLevel.Error,
		Severity.Critical => LogLevel.Critical,
		_ => LogLevel.Information
	};
}
