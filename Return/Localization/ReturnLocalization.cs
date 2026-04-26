#pragma warning disable CS1591
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Resources;

namespace Return.Localization;

/// <summary>
/// [TR] Hata kodu mesaj çözümleyici. .resx tabanlı TR/EN destekler, kullanıcı override'a izin verir.
/// <para></para>
/// [EN] Error code message resolver. Supports .resx based TR/EN, allows user overrides.
/// </summary>
public static class ReturnLocalization
{
	private static readonly ConcurrentDictionary<(int Code, string Culture), string> _overrides = new();
	private static readonly ResourceManager _manager = new(
		"Return.Resources.ErrorMessages", typeof(ReturnLocalization).Assembly);

	/// <summary>
	/// [TR] Özel mesaj çözümleyici. ReturnHooks pattern ile uyumlu.
	/// <para></para>
	/// [EN] Custom message resolver. Compatible with ReturnHooks pattern.
	/// </summary>
	public static Func<int, string?>? CustomResolver { get; set; }

	/// <summary>
	/// [TR] Mevcut kültürün iki harfli dil kodu.
	/// <para></para>
	/// [EN] Current culture's two-letter language code.
	/// </summary>
	public static string CurrentCultureName =>
		CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

	/// <summary>
	/// [TR] Hata kodu için kullanıcı mesajı kaydeder.
	/// <para></para>
	/// [EN] Registers a user message for an error code.
	/// </summary>
	public static void RegisterMessage(int code, string message, string? cultureName = null)
	{
		var culture = cultureName ?? CurrentCultureName ?? "en";
		_overrides[(code, culture)] = message;
	}

	/// <summary>
	/// [TR] Birden fazla hata kodu mesajı kaydeder.
	/// <para></para>
	/// [EN] Registers messages for multiple error codes.
	/// </summary>
	public static void RegisterMessages(IDictionary<int, string> messages, string? cultureName = null)
	{
		foreach (var kvp in messages)
			RegisterMessage(kvp.Key, kvp.Value, cultureName);
	}

	/// <summary>
	/// [TR] EN/TR mesaj çifti olarak birden fazla hata kodu kaydeder.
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
	/// [TR] Tüm kullanıcı mesajlarını temizler.
	/// <para></para>
	/// [EN] Clears all user-registered messages.
	/// </summary>
	public static void ClearOverrides() => _overrides.Clear();

	/// <summary>
	/// [TR] Hata koduna karşılık gelen mesajı çözer.
	/// Öncelik: CustomResolver > kullanıcı override > .resx > null.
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
