using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Return.Abstract;
using Return.Context;

namespace Return.Structs;

/// <summary>
/// [TR] Kritik hata içeren, Data taşıyan readonly record struct. Heap allocation yok.
/// Status her zaman false. Sistemsel düzeyde ciddi başarısızlıklar için kullanılır.
/// <para></para>
/// [EN] Readonly record struct carrying data with a critical error. Zero heap allocation.
/// Status is always false. Used for severe system-level failures.
/// </summary>
/// <typeparam name="T">
/// [TR] Data tipi.
/// <para></para>
/// [EN] The type of the data.
/// </typeparam>
public readonly record struct CriticalReturnStruct<T>(
	T? Data = default,
	string? Message = null,
	[property: JsonIgnore] Exception? Exception = null,
	bool Status = false,
	int? ErrorCode = null,
	ReturnContext? Context = null) : IReturn<T>, IContextCarrier
{
	/// <summary>
	/// [TR] Sonucun önem seviyesi. Her zaman Critical.
	/// <para></para>
	/// [EN] Severity of the result. Always Critical.
	/// </summary>
	public Severity Severity => Severity.Critical;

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
