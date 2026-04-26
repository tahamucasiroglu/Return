using System;
using Return.Abstract;
using Return.Context;

namespace Return.Structs;

/// <summary>
/// [TR] Başarılı durumları temsil eden readonly record struct. Heap allocation yok.
/// Status her zaman true.
/// <para></para>
/// [EN] Readonly record struct representing success states. Zero heap allocation. Status is always true.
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
	/// [TR] Hata kodu. Null ise kod belirtilmemiştir.
	/// <para></para>
	/// [EN] Error code. Null means no code specified.
	/// </summary>
	public int? ErrorCode { get; init; }

	/// <summary>
	/// [TR] Ek baglam bilgisi. Null ise kullanilmamistir.
	/// <para></para>
	/// [EN] Additional context. Null means not used.
	/// </summary>
	public ReturnContext? Context { get; init; }

	/// <summary>
	/// [TR] Varsayılan değerlerle bir SuccessReturnStruct oluşturur.
	/// <para></para>
	/// [EN] Creates a SuccessReturnStruct with default values.
	/// </summary>
	public SuccessReturnStruct()
	{
		Status = true;
		Message = null;
		Exception = null;
		ErrorCode = null;
		Context = null;
	}

	/// <summary>
	/// [TR] Mesaj ve exception ile bir SuccessReturnStruct oluşturur.
	/// <para></para>
	/// [EN] Creates a SuccessReturnStruct with message and exception.
	/// </summary>
	public SuccessReturnStruct(string? message, Exception? exception)
	{
		Status = true;
		Message = message;
		Exception = exception;
		ErrorCode = null;
		Context = null;
	}
}
