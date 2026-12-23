using System.Diagnostics.CodeAnalysis;

namespace Return.Pure.Abstract;

/// <summary>
/// [TR] Data taşıyan IReturn generic interface'i.
/// <para></para>
/// [EN] Generic IReturn interface that carries data.
/// </summary>
/// <typeparam name="T">
/// [TR] Dönen veri tipi.
/// <para></para>
/// [EN] The type of the returned data.
/// </typeparam>
public interface IReturn<T> : IReturn
{
	/// <summary>
	/// [TR] Dönülen veri.
	/// <para></para>
	/// [EN] The returned data.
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
	/// [TR] Status true ve Data null değilse true döner.
	/// <para></para>
	/// [EN] Returns true if Status is true and Data is not null.
	/// </summary>
	[MemberNotNullWhen(true, nameof(Data))]
	bool CheckStatusAndData { get; }
}
