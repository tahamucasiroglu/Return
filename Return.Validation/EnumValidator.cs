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
	/// [TR] Deger tanimliysa ya da [Flags] enum'da yalniz tanimli bitlerden olusuyorsa true doner.
	/// <para></para>
	/// [EN] True when the value is defined or, for a [Flags] enum, consists of defined bits only.
	/// </summary>
	internal static bool IsValid<TEnum>(TEnum value) where TEnum : struct, Enum =>
		Enum.IsDefined(value) || Flags<TEnum>.IsCombination(value);

	private static class Flags<TEnum> where TEnum : struct, Enum
	{
		private static readonly bool _isFlags = typeof(TEnum).IsDefined(typeof(FlagsAttribute), inherit: false);
		private static readonly ulong _definedBits = Enum.GetValues<TEnum>().Aggregate(0UL, (bits, value) => bits | ToBits(value));

		public static bool IsCombination(TEnum value)
		{
			var bits = ToBits(value);
			return _isFlags && bits != 0 && (bits & ~_definedBits) == 0;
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
