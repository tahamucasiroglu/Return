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
public readonly record struct SuccessReturnStruct : IReturn
{
	/// <summary>
	/// [TR] Sonucun önem seviyesi. Her zaman Success.
	/// <para></para>
	/// [EN] Severity of the result. Always Success.
	/// </summary>
	public Severity Severity => Severity.Success;

	/// <summary>
	/// [TR] İşlemin başarılı olup olmadığını belirtir. Her zaman true.
	/// <para></para>
	/// [EN] Indicates whether the operation was successful. Always true.
	/// </summary>
	public bool Status { get; init; } = true;

	/// <summary>
	/// [TR] Sonuç mesajı. Null olabilir.
	/// <para></para>
	/// [EN] Result message. Can be null.
	/// </summary>
	public string? Message { get; init; }

	/// <summary>
	/// [TR] Hata oluştuysa ilgili Exception; aksi halde null.
	/// <para></para>
	/// [EN] Exception instance if an error occurred; otherwise null.
	/// </summary>
	public Exception? Exception { get; init; }

	/// <summary>
	/// [TR] Varsayılan değerlerle (Status = true) bir SuccessReturnStruct oluşturur.
	/// <para></para>
	/// [EN] Creates a SuccessReturnStruct with default values (Status = true).
	/// </summary>
	public SuccessReturnStruct() { Message = null; Exception = null; }

	/// <summary>
	/// [TR] Mesaj ve exception ile bir SuccessReturnStruct oluşturur.
	/// <para></para>
	/// [EN] Creates a SuccessReturnStruct with message and exception.
	/// </summary>
	public SuccessReturnStruct(string? message, Exception? exception)
	{
		Message = message;
		Exception = exception;
		Status = true;
	}
}
