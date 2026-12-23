using System;
using System.Text.Json.Serialization;
using Return.Abstract;
using Return.Context;

namespace Return.Structs;

/// <summary>
/// [TR] Kritik hata durumlarını temsil eden readonly record struct. Heap allocation yok.
/// Status her zaman false. Sistemsel düzeyde ciddi başarısızlıklar için kullanılır.
/// <para></para>
/// [EN] Readonly record struct representing critical error states. Zero heap allocation.
/// Status is always false. Used for severe system-level failures.
/// </summary>
public readonly record struct CriticalReturnStruct(
	string? Message = null,
	[property: JsonIgnore] Exception? Exception = null,
	bool Status = false,
	int? ErrorCode = null,
	ReturnContext? Context = null) : IReturn, IContextCarrier
{
	/// <summary>
	/// [TR] Sonucun önem seviyesi. Her zaman Critical.
	/// <para></para>
	/// [EN] Severity of the result. Always Critical.
	/// </summary>
	public Severity Severity => Severity.Critical;

	IReturn IContextCarrier.WithContextCore(ReturnContext context) => this with { Context = context };
}
