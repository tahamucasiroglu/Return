#pragma warning disable CS1591
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Return.Abstract;

namespace Return.Logging;

/// <summary>
/// [TR] IReturn ve IReturn&lt;T&gt; için manuel loglama extension method'ları.
/// Kod içinde developer istediğinde kullanır. Auto-log'dan bağımsızdır.
/// <para></para>
/// [EN] Manual logging extension methods for IReturn and IReturn&lt;T&gt;.
/// Used by developers in code when needed. Independent from auto-logging.
/// </summary>
public static class ReturnLogExtensions
{
	private static IReturnLogger? _manualLogger;

	/// <summary>
	/// [TR] Manuel loglama için logger'ı ayarlar. DI tarafından otomatik çağrılır.
	/// <para></para>
	/// [EN] Sets the logger for manual logging. Called automatically by DI.
	/// </summary>
	internal static void SetLogger(IReturnLogger logger) => _manualLogger = logger;

	/// <summary>
	/// [TR] Verilen logger hâlâ kullanımdaysa bırakır; başka bir host kendininkini koyduysa dokunmaz.
	/// <para></para>
	/// [EN] Releases the given logger if it is still in use; does nothing when another host has set its own.
	/// </summary>
	internal static void ClearLogger(IReturnLogger logger) => Interlocked.CompareExchange(ref _manualLogger, null, logger);

	/// <summary>
	/// [TR] Varsayılan ayarlarla loglar. Ayarlardaki dil ve template kullanılır.
	/// <para></para>
	/// [EN] Logs with default settings. Uses configured language and template.
	/// </summary>
	public static IReturn Log(this IReturn result)
	{
		_manualLogger?.Log(result);
		return result;
	}

	/// <summary>
	/// [TR] Özel mesaj ile loglar.
	/// <para></para>
	/// [EN] Logs with a custom message.
	/// </summary>
	public static IReturn Log(this IReturn result, string customMessage)
	{
		_manualLogger?.Log(result, customMessage, null, null, null);
		return result;
	}

	/// <summary>
	/// [TR] Tam kontrollü loglama. Seviye, dil ve template override edilebilir.
	/// <para></para>
	/// [EN] Full-control logging. Level, language, and template can be overridden.
	/// </summary>
	public static IReturn Log(this IReturn result, string? customMessage = null, LogLevel? level = null, LogLanguage? language = null, string? template = null)
	{
		_manualLogger?.Log(result, customMessage, level, language, template);
		return result;
	}

	/// <summary>
	/// [TR] Warning seviyesinde loglar.
	/// <para></para>
	/// [EN] Logs at Warning level.
	/// </summary>
	public static IReturn LogWarning(this IReturn result, string? customMessage = null)
	{
		_manualLogger?.Log(result, customMessage, LogLevel.Warning, null, null);
		return result;
	}

	/// <summary>
	/// [TR] Error seviyesinde loglar.
	/// <para></para>
	/// [EN] Logs at Error level.
	/// </summary>
	public static IReturn LogError(this IReturn result, string? customMessage = null)
	{
		_manualLogger?.Log(result, customMessage, LogLevel.Error, null, null);
		return result;
	}

	/// <summary>
	/// [TR] Critical seviyesinde loglar.
	/// <para></para>
	/// [EN] Logs at Critical level.
	/// </summary>
	public static IReturn LogCritical(this IReturn result, string? customMessage = null)
	{
		_manualLogger?.Log(result, customMessage, LogLevel.Critical, null, null);
		return result;
	}

	/// <summary>
	/// [TR] Türkçe olarak loglar.
	/// <para></para>
	/// [EN] Logs in Turkish.
	/// </summary>
	public static IReturn LogTurkish(this IReturn result, string? customMessage = null)
	{
		_manualLogger?.Log(result, customMessage, null, LogLanguage.Turkish, null);
		return result;
	}

	/// <summary>
	/// [TR] Özel template ile loglar. Tek string verilen çağrıda bu metot değil Log(customMessage) seçilir;
	/// yalnız template vermek için LogWithTemplate kullanın.
	/// <para></para>
	/// [EN] Logs with a custom template. A call with a single string binds to Log(customMessage) instead of this method;
	/// to pass only a template use LogWithTemplate.
	/// </summary>
	public static IReturn Log(this IReturn result, string template, string? customMessage = null)
		=> result.LogWithTemplate(template, customMessage);

	/// <summary>
	/// [TR] Özel template ile loglar.
	/// <para></para>
	/// [EN] Logs with a custom template.
	/// </summary>
	public static IReturn LogWithTemplate(this IReturn result, string template, string? customMessage = null)
	{
		_manualLogger?.Log(result, customMessage, null, null, template);
		return result;
	}
}
