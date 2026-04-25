using System;
using Return.Abstract;

namespace Return.Structs;

/// <summary>
/// [TR] Başarılı durumları temsil eden readonly record struct. Heap allocation yok.
/// Status her zaman true. Reference type yerine value type kullanarak GC baskısını azaltır.
/// <para></para>
/// [EN] Readonly record struct representing success states. Zero heap allocation.
/// Status is always true. Reduces GC pressure by using value type instead of reference type.
/// </summary>
public readonly record struct SuccessReturnStruct(
	string? Message = null,
	Exception? Exception = null,
	bool Status = true) : IReturn;
