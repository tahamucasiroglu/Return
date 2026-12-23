#pragma warning disable CS1591
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Resources;

namespace Return.Localization;

/// <summary>
/// [TR] Desteklenen diller. ReturnLocalization.Language ile ayarlanir.
/// <para></para>
/// [EN] Supported languages. Set via ReturnLocalization.Language.
/// </summary>
public enum ReturnLanguage
{
	/// <summary>
	/// [TR] Sistem kulturunu kullanir (CultureInfo.CurrentUICulture).
	/// [EN] Uses system culture (CultureInfo.CurrentUICulture).
	/// </summary>
	Auto = 0,

	/// <summary>
	/// English
	/// </summary>
	English = 1,

	/// <summary>
	/// Turkce
	/// </summary>
	Turkish = 2
}

/// <summary>
/// [TR] Hata kodu mesaj cozumleyici. .resx tabanli TR/EN destekler, kullanici override'a izin verir.
/// <para></para>
/// [EN] Error code message resolver. Supports .resx based TR/EN, allows user overrides.
/// </summary>
public static class ReturnLocalization
{
	private static readonly ConcurrentDictionary<(int Code, string Culture), string> _overrides = new();
	private static readonly ResourceManager _manager = new(
		"Return.Resources.ErrorMessages", typeof(ReturnLocalization).Assembly);

	// Kültür belirtilmeden yapılan kayıtların anahtarı; hiçbir dilde karşılık yoksa son çare olarak bakılır.
	private const string AnyCulture = "";

	// InvariantGlobalization açıkken kültür nesnesi kurulamaz ve Türkçe uydu derlemesi yüklenemez.
	private static readonly Lazy<CultureInfo?> _turkish = new(() =>
	{
		try { return CultureInfo.GetCultureInfo("tr"); }
		catch (CultureNotFoundException) { return null; }
	});

	private static ReturnLanguage _language = ReturnLanguage.Auto;

	/// <summary>
	/// [TR] Dil ayari. Auto = sistem kulturunu kullanir.
	/// <para></para>
	/// [EN] Language setting. Auto = uses system culture.
	/// </summary>
	public static ReturnLanguage Language
	{
		get => _language;
		set => _language = value;
	}

	/// <summary>
	/// [TR] Ozel mesaj cozumleyici. ReturnHooks pattern ile uyumlu.
	/// <para></para>
	/// [EN] Custom message resolver. Compatible with ReturnHooks pattern.
	/// </summary>
	public static Func<int, string?>? CustomResolver { get; set; }

	/// <summary>
	/// [TR] Secilen dile gore iki harfli dil kodu.
	/// <para></para>
	/// [EN] Two-letter language code based on selected language.
	/// </summary>
	public static string CurrentCultureName =>
		_language switch
		{
			ReturnLanguage.English => "en",
			ReturnLanguage.Turkish => "tr",
			_ => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName
		};

	/// <summary>
	/// [TR] Hata kodu icin kullanici mesaji kaydeder. Kültür adı büyük/küçük harfe duyarsızdır;
	/// "tr-TR" gibi bölgesel kayıt, "tr" için ayrı kayıt yoksa orada da kullanılır.
	/// Kültür verilmezse mesaj o anki dile ve ayrıca karşılığı olmayan bütün dillere kaydedilir.
	/// <para></para>
	/// [EN] Registers a user message for an error code. The culture name is case-insensitive;
	/// a regional registration such as "tr-TR" also serves "tr" when that has none of its own.
	/// Without a culture the message is registered for the current language and as the fallback for every other one.
	/// </summary>
	public static void RegisterMessage(int code, string message, string? cultureName = null)
	{
		var culture = Normalize(cultureName ?? CurrentCultureName);
		_overrides[(code, culture)] = message;

		if (cultureName is null)
			_overrides[(code, AnyCulture)] = message;

		var parent = ParentOf(culture);
		if (parent != culture)
			_overrides[(code, RegionalKey(parent))] = message;
	}

	/// <summary>
	/// [TR] Birden fazla hata kodu mesaji kaydeder.
	/// <para></para>
	/// [EN] Registers messages for multiple error codes.
	/// </summary>
	public static void RegisterMessages(IDictionary<int, string> messages, string? cultureName = null)
	{
		foreach (var kvp in messages)
			RegisterMessage(kvp.Key, kvp.Value, cultureName);
	}

	/// <summary>
	/// [TR] EN/TR mesaj cifti olarak birden fazla hata kodu kaydeder.
	/// <para></para>
	/// [EN] Registers multiple error codes with EN/TR message pairs.
	/// </summary>
	public static void Register(IDictionary<int, (string en, string tr)> messages)
	{
		foreach (var kvp in messages)
		{
			_overrides[(kvp.Key, "en")] = kvp.Value.en;
			_overrides[(kvp.Key, "tr")] = kvp.Value.tr;
		}
	}

	/// <summary>
	/// [TR] Tum kullanici mesajlarini temizler.
	/// <para></para>
	/// [EN] Clears all user-registered messages.
	/// </summary>
	public static void ClearOverrides() => _overrides.Clear();

	/// <summary>
	/// [TR] Hata koduna karsilik gelen mesaji cozer. Sira:
	/// CustomResolver, istenen dilin kaydı, istenen dilin hazır mesajı (en/tr), İngilizce kayıt,
	/// kültürsüz kayıt, hazır İngilizce mesaj. Hiçbiri yoksa null.
	/// <para></para>
	/// [EN] Resolves the message for an error code. Order:
	/// CustomResolver, registration for the requested language, built-in message of that language (en/tr),
	/// English registration, registration without a culture, built-in English message. Null when none exists.
	/// </summary>
	public static string? Resolve(int code, string? cultureName = null)
	{
		var custom = CustomResolver?.Invoke(code);
		if (custom is not null) return custom;

		var culture = Normalize(cultureName ?? CurrentCultureName);

		return FindRegistered(code, culture)
			?? FindBuiltIn(code, ParentOf(culture))
			?? FindRegistered(code, "en")
			?? FindRegistered(code, AnyCulture)
			?? ReadResource(code, CultureInfo.InvariantCulture);
	}

	private static string? FindRegistered(int code, string culture)
	{
		if (_overrides.TryGetValue((code, culture), out var message))
			return message;

		var parent = ParentOf(culture);
		if (_overrides.TryGetValue((code, parent), out message))
			return message;

		return _overrides.TryGetValue((code, RegionalKey(parent)), out message) ? message : null;
	}

	private static string? FindBuiltIn(int code, string language) => language switch
	{
		"en" => ReadResource(code, CultureInfo.InvariantCulture),
		"tr" when _turkish.Value is { } turkish => ReadResource(code, turkish),
		_ => null
	};

	// Ana derlemedeki kaynak İngilizcedir, değişmez kültürle okunur.
	private static string? ReadResource(int code, CultureInfo culture)
	{
		try
		{
			return _manager.GetString(code.ToString(CultureInfo.InvariantCulture), culture);
		}
		catch
		{
			// Mesaj bulunamaması, hata sonucunun üretilmesini engellememeli.
			return null;
		}
	}

	private static string Normalize(string culture) => culture.ToLowerInvariant();

	private static string ParentOf(string culture)
	{
		var separator = culture.IndexOf('-');
		return separator < 0 ? culture : culture[..separator];
	}

	private static string RegionalKey(string language) => language + "-*";
}
