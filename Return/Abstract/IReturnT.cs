using System;
using System.Diagnostics.CodeAnalysis;

namespace Return.Abstract;

/// <summary>
/// [TR] Veri taşıyan IReturn yapısı. T tipi Data içerir.
/// <para></para>
/// [EN] IReturn structure that carries data. Contains Data of type T.
/// </summary>
public interface IReturn<T> : IReturn
{
	/// <summary>
	/// [TR] Dönülen veri. Eğer null ise IsDataNull/IsDataNotNull kullanarak kontrol edin.
	/// <para></para>
	/// [EN] The returned data. If null, use IsDataNull/IsDataNotNull to check.
	/// </summary>
	T? Data { get; init; }

	/// <summary>
	/// [TR] Data null ise true döner.
	/// <para></para>
	/// [EN] Returns true if Data is null.
	/// </summary>
	[MemberNotNullWhen(false, nameof(Data))]
	bool IsDataNull { get; }

	/// <summary>
	/// [TR] Data null değilse true döner.
	/// <para></para>
	/// [EN] Returns true if Data is not null.
	/// </summary>
	[MemberNotNullWhen(true, nameof(Data))]
	bool IsDataNotNull { get; }

	/// <summary>
	/// [TR] Hem Status true hem de Data null değilse true döner.
	/// <para></para>
	/// [EN] Returns true if both Status is true and Data is not null.
	/// </summary>
	[MemberNotNullWhen(true, nameof(Data))]
	bool CheckStatusAndData { get; }
}
