using System;
using System.Text.Json.Serialization;
using Return.Abstract;
using Return.Context;

namespace Return.Structs;

/// <summary>
/// [TR] Başarılı ancak uyarı içeren durumlar. Heap allocation yok. Status her zaman true.
/// <para></para>
/// [EN] Readonly record struct representing success with warning. Zero heap allocation. Status is always true.
/// </summary>
public readonly record struct WarningReturnStruct : IReturn, IContextCarrier
{
	/// <summary>
	/// [TR] Sonucun önem seviyesi. Warning; Status false ise (ör. default değer) Error.
	/// <para></para>
	/// [EN] Severity of the result. Warning, or Error when Status is false (e.g. a default value).
	/// </summary>
	public Severity Severity => Status ? Severity.Warning : Severity.Error;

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
	[JsonIgnore]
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
	/// [TR] Varsayılan değerlerle bir WarningReturnStruct oluşturur.
	/// <para></para>
	/// [EN] Creates a WarningReturnStruct with default values.
	/// </summary>
	public WarningReturnStruct()
	{
		Status = true;
		Message = null;
		Exception = null;
		ErrorCode = null;
		Context = null;
	}

	/// <summary>
	/// [TR] Mesaj ve exception ile bir WarningReturnStruct oluşturur.
	/// <para></para>
	/// [EN] Creates a WarningReturnStruct with message and exception.
	/// </summary>
	public WarningReturnStruct(string? message, Exception? exception)
	{
		Status = true;
		Message = message;
		Exception = exception;
		ErrorCode = null;
		Context = null;
	}

	IReturn IContextCarrier.WithContextCore(ReturnContext context) => this with { Context = context };
}
