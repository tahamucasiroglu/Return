using System;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Return.Validation;

/// <summary>
/// [TR] Enum degerlerinin tanimli olup olmadigini kontrol eden validator.
/// <para></para>
/// [EN] Validator that checks if enum values are defined.
/// </summary>
public static class EnumValidator
{
	/// <summary>
	/// [TR] Enum degerinin tanimli olup olmadigini kontrol eder. Enum.IsDefined gibi davranir:
	/// [Flags] birlesimleri ayrica tanimlanmadiysa false doner.
	/// <para></para>
	/// [EN] Checks if the enum value is defined. Behaves like Enum.IsDefined:
	/// [Flags] combinations return false unless they are defined themselves.
	/// </summary>
	public static bool IsDefined<TEnum>(TEnum value) where TEnum : struct, Enum => Enum.IsDefined(value);

	/// <summary>
	/// [TR] Deger tanimliysa ya da [Flags] enum'da tanimli uyelerin birlesimiyse true doner.
	/// <para></para>
	/// [EN] True when the value is defined or, for a [Flags] enum, is a combination of defined members.
	/// </summary>
	internal static bool IsValid<TEnum>(TEnum value) where TEnum : struct, Enum =>
		Enum.IsDefined(value) || Flags<TEnum>.IsCombination(value);

	private static class Flags<TEnum> where TEnum : struct, Enum
	{
		private static readonly bool _isFlags = typeof(TEnum).IsDefined(typeof(FlagsAttribute), inherit: false);
		private static readonly ulong[] _members = Enum.GetValues<TEnum>().Select(ToBits).ToArray();

		public static bool IsCombination(TEnum value)
		{
			var bits = ToBits(value);
			if (!_isFlags || bits == 0)
				return false;

			// Butun bitleri tek maskede toplamak yetmez: All = ~0 tanimliysa her sayi gecerli gorunurdu.
			var covered = 0UL;
			foreach (var member in _members)
			{
				if ((member & ~bits) == 0)
					covered |= member;
			}

			return covered == bits;
		}

		// Convert.ToUInt64 negatif degerde OverflowException verir.
		private static ulong ToBits(TEnum value) => Unsafe.SizeOf<TEnum>() switch
		{
			1 => Unsafe.As<TEnum, byte>(ref value),
			2 => Unsafe.As<TEnum, ushort>(ref value),
			4 => Unsafe.As<TEnum, uint>(ref value),
			_ => Unsafe.As<TEnum, ulong>(ref value)
		};
	}
}
