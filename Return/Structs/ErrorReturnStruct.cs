using System;
using System.Text.Json.Serialization;
using Return.Abstract;
using Return.Context;

namespace Return.Structs;

/// <summary>
/// [TR] Hatalı durumları temsil eden readonly record struct. Heap allocation yok.
/// Status her zaman false. Reference type yerine value type kullanarak GC baskısını azaltır.
/// <para></para>
/// [EN] Readonly record struct representing error states. Zero heap allocation.
/// Status is always false. Reduces GC pressure by using value type instead of reference type.
/// </summary>
public readonly record struct ErrorReturnStruct(
	string? Message = null,
	[property: JsonIgnore] Exception? Exception = null,
	bool Status = false,
	int? ErrorCode = null,
	ReturnContext? Context = null) : IReturn, IContextCarrier
{
	/// <summary>
	/// [TR] Sonucun önem seviyesi. Her zaman Error.
	/// <para></para>
	/// [EN] Severity of the result. Always Error.
	/// </summary>
	public Severity Severity => Severity.Error;

	IReturn IContextCarrier.WithContextCore(ReturnContext context) => this with { Context = context };
}
