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
	/// [TR] Hata kodu icin kullanici mesaji kaydeder.
	/// <para></para>
	/// [EN] Registers a user message for an error code.
	/// </summary>
	public static void RegisterMessage(int code, string message, string? cultureName = null)
	{
		var culture = cultureName ?? CurrentCultureName ?? "en";
		_overrides[(code, culture)] = message;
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
	/// [TR] Hata koduna karsilik gelen mesaji cozer.
	/// Oncelik: CustomResolver > kullanici override > .resx > null.
	/// <para></para>
	/// [EN] Resolves the message for an error code.
	/// Priority: CustomResolver > user override > .resx > null.
	/// </summary>
	public static string? Resolve(int code, string? cultureName = null)
	{
		var custom = CustomResolver?.Invoke(code);
		if (custom is not null) return custom;

		var culture = cultureName ?? CurrentCultureName ?? "en";

		if (_overrides.TryGetValue((code, culture), out var registered))
			return registered;

		try
		{
			var ci = new CultureInfo(culture);
			return _manager.GetString(code.ToString(), ci);
		}
		catch
		{
			return null;
		}
	}
}
