using System;
using Return.Abstract;
using Return.Context;

namespace Return.Structs;

/// <summary>
/// [TR] Başarılı durumları taşıyan, Data içeren readonly record struct. Heap allocation yok.
/// Status her zaman true. Property tabanlı null kontrolü AggressiveInlining ile optimize edilmiştir.
/// <para></para>
/// [EN] Readonly record struct carrying data for success states. Zero heap allocation.
/// Status is always true. Property-based null checks optimized with AggressiveInlining.
/// </summary>
/// <typeparam name="T">
/// [TR] Data tipi.
/// <para></para>
/// [EN] The type of the data.
/// </typeparam>
public readonly record struct SuccessReturnStruct<T>(
	T? Data = default,
	string? Message = null,
	Exception? Exception = null,
	bool Status = true,
	int? ErrorCode = null,
	ReturnContext? Context = null) : IReturn<T>
{
	/// <summary>
	/// [TR] Sonucun önem seviyesi. Her zaman Success.
	/// <para></para>
	/// [EN] Severity of the result. Always Success.
	/// </summary>
	public Severity Severity => Severity.Success;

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

	/// <summary>
	/// [TR] T tipinden SuccessReturnStruct&lt;T&gt; tipine örtük dönüşüm sağlar.
	/// <para></para>
	/// [EN] Provides implicit conversion from T to SuccessReturnStruct&lt;T&gt;.
	/// </summary>
	public static implicit operator SuccessReturnStruct<T>(T? data) => new(data);
}
