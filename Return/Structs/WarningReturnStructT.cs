using System;
using Return.Abstract;
using Return.Context;

namespace Return.Structs;

/// <summary>
/// [TR] Başarılı ancak uyarı içeren, Data taşıyan readonly record struct. Heap allocation yok.
/// Status her zaman true. İşlem başarılıdır ama dikkat gerektiren bir durum vardır.
/// <para></para>
/// [EN] Readonly record struct carrying data with a warning. Zero heap allocation.
/// Status is always true. The operation succeeded but there is a condition that requires attention.
/// </summary>
/// <typeparam name="T">
/// [TR] Data tipi.
/// <para></para>
/// [EN] The type of the data.
/// </typeparam>
public readonly record struct WarningReturnStruct<T>(
	T? Data = default,
	string? Message = null,
	Exception? Exception = null,
	bool Status = true,
	int? ErrorCode = null,
	ReturnContext? Context = null) : IReturn<T>
{
	/// <summary>
	/// [TR] Sonucun önem seviyesi. Her zaman Warning.
	/// <para></para>
	/// [EN] Severity of the result. Always Warning.
	/// </summary>
	public Severity Severity => Severity.Warning;

	/// <summary>
	/// [TR] Data null ise true döner.
	/// <para></para>
	/// [EN] Returns true if Data is null.
	/// </summary>
	public bool IsDataNull => Data is null;

	/// <summary>
	/// [TR] Data null değilse true döner.
	/// <para></para>
	/// [EN] Returns true if Data is not null.
	/// </summary>
	public bool IsDataNotNull => Data is not null;

	/// <summary>
	/// [TR] Status true ve Data null değilse true döner.
	/// <para></para>
	/// [EN] Returns true if Status is true and Data is not null.
	/// </summary>
	public bool CheckStatusAndData => Status && IsDataNotNull;
}
