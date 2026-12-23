using System;
using System.Text.Json.Serialization;
using Return.Context;

namespace Return.Abstract;

/// <summary>
/// [TR] Temel status/message/exception/severity bilgisini tutan interface.
/// <para></para>
/// [EN] Interface that holds basic status, message, exception, and severity information.
/// </summary>
public interface IReturn
{
	/// <summary>
	/// [TR] İşlemin başarılı olup olmadığını belirtir.
	/// <para></para>
	/// [EN] Indicates whether the operation was successful.
	/// </summary>
	bool Status { get; init; }

	/// <summary>
	/// [TR] Sonucun önem seviyesini belirtir.
	/// <para></para>
	/// [EN] Indicates the severity level of the result.
	/// </summary>
	Severity Severity { get; }

	/// <summary>
	/// [TR] Başarısızsa hata mesajı; başarılıysa null olabilir.
	/// <para></para>
	/// [EN] Error message when the operation fails; can be null when successful.
	/// </summary>
	string? Message { get; init; }

	/// <summary>
	/// [TR] Hata oluştuysa ilgili Exception; aksi halde null olabilir.
	/// <para></para>
	/// [EN] Exception instance if an error occurred; otherwise null.
	/// </summary>
	/// <remarks>
	/// [TR] JSON çıktısına yazılmaz: iç ayrıntıları sızdırır, fırlatılmış istisnayı System.Text.Json yazamaz.
	/// <para></para>
	/// [EN] Not written to JSON: it would leak internals, and System.Text.Json cannot write a thrown exception.
	/// </remarks>
	[JsonIgnore]
	Exception? Exception { get; init; }

	/// <summary>
	/// [TR] Hata kodu. Null ise kod belirtilmemiştir. ReturnErrorCode enum veya kendi int kodunuz kullanılabilir.
	/// <para></para>
	/// [EN] Error code. Null means no code specified. Use ReturnErrorCode enum or your own int code.
	/// </summary>
	int? ErrorCode { get; init; }

	/// <summary>
	/// [TR] Ek baglam bilgisi. TraceId, Timestamp, Metadata. Null ise kullanilmamistir.
	/// <para></para>
	/// [EN] Additional context. TraceId, Timestamp, Metadata. Null means not used.
	/// </summary>
	ReturnContext? Context { get; init; }
}
