using System;
using System.Collections.Concurrent;
using Return.Abstract;
using Return.Concrete;

namespace Return.Validation;

/// <summary>
/// [TR] Enum degerlerinin tanimli olup olmadigini kontrol eden validator.
/// Performans icin Enum.IsDefined sonuclari cache'lenir.
/// <para></para>
/// [EN] Validator that checks if enum values are defined.
/// Enum.IsDefined results are cached for performance.
/// </summary>
public static class EnumValidator
{
	private static readonly ConcurrentDictionary<(Type EnumType, object Value), bool> _cache = new();

	/// <summary>
	/// [TR] Enum degerinin tanimli olup olmadigini kontrol eder.
	/// <para></para>
	/// [EN] Checks if the enum value is defined.
	/// </summary>
	public static bool IsDefined<TEnum>(TEnum value) where TEnum : struct, Enum
	{
		var key = (typeof(TEnum), (object)value);
		return _cache.GetOrAdd(key, static k => Enum.IsDefined((Type)k.EnumType, k.Value));
	}
}
