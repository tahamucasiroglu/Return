using System;
using System.Text.Json.Serialization;

namespace Return.Pure.Abstract;

/// <summary>
/// [TR] Temel status/message/exception bilgisini tutan minimal interface.
/// <para></para>
/// [EN] Minimal interface holding basic status, message, and exception information.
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
}
