using System;
using Return.Abstract;

namespace Return.Structs;

/// <summary>
/// [TR] Başarılı ancak uyarı içeren durumları temsil eden readonly record struct. Heap allocation yok.
/// Status her zaman true. İşlem başarılıdır ama dikkat gerektiren bir durum vardır.
/// <para></para>
/// [EN] Readonly record struct representing success states with a warning. Zero heap allocation.
/// Status is always true. The operation succeeded but there is a condition that requires attention.
/// </summary>
public readonly record struct WarningReturnStruct : IReturn
{
	/// <summary>
	/// [TR] Sonucun önem seviyesi. Her zaman Warning.
	/// <para></para>
	/// [EN] Severity of the result. Always Warning.
	/// </summary>
	public Severity Severity => Severity.Warning;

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
	/// [TR] Varsayılan değerlerle (Status = true) bir WarningReturnStruct oluşturur.
	/// <para></para>
	/// [EN] Creates a WarningReturnStruct with default values (Status = true).
	/// </summary>
	public WarningReturnStruct() { Message = null; Exception = null; }

	/// <summary>
	/// [TR] Mesaj ve exception ile bir WarningReturnStruct oluşturur.
	/// <para></para>
	/// [EN] Creates a WarningReturnStruct with message and exception.
	/// </summary>
	public WarningReturnStruct(string? message, Exception? exception)
	{
		Message = message;
		Exception = exception;
		Status = true;
	}
}
