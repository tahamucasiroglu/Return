using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Return.Abstract;
using Return.Context;

namespace Return.Structs;

/// <summary>
/// [TR] Hata içeren, Data taşıyan readonly record struct. Heap allocation yok.
/// Status her zaman false. Property tabanlı null kontrolü AggressiveInlining ile optimize edilmiştir.
/// <para></para>
/// [EN] Readonly record struct carrying data with an error. Zero heap allocation.
/// Status is always false. Property-based null checks optimized with AggressiveInlining.
/// </summary>
/// <typeparam name="T">
/// [TR] Data tipi.
/// <para></para>
/// [EN] The type of the data.
/// </typeparam>
public readonly record struct ErrorReturnStruct<T>(
	T? Data = default,
	string? Message = null,
	[property: JsonIgnore] Exception? Exception = null,
	bool Status = false,
	int? ErrorCode = null,
	ReturnContext? Context = null) : IReturn<T>, IContextCarrier
{
	/// <summary>
	/// [TR] Sonucun önem seviyesi. Her zaman Error.
	/// <para></para>
	/// [EN] Severity of the result. Always Error.
	/// </summary>
	public Severity Severity => Severity.Error;

	/// <summary>
	/// [TR] Data null ise true döner.
	/// <para></para>
	/// [EN] Returns true if Data is null.
	/// </summary>
	[MemberNotNullWhen(false, nameof(Data))]
	public bool IsDataNull => Data is null;

	/// <summary>
	/// [TR] Data null değilse true döner.
	/// <para></para>
	/// [EN] Returns true if Data is not null.
	/// </summary>
	[MemberNotNullWhen(true, nameof(Data))]
	public bool IsDataNotNull => Data is not null;

	/// <summary>
	/// [TR] Status true ve Data null değilse true döner.
	/// <para></para>
	/// [EN] Returns true if Status is true and Data is not null.
	/// </summary>
	[MemberNotNullWhen(true, nameof(Data))]
	public bool CheckStatusAndData => Status && IsDataNotNull;

	IReturn IContextCarrier.WithContextCore(ReturnContext context) => this with { Context = context };
}
