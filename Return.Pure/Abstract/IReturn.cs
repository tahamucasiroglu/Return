using System;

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
	Exception? Exception { get; init; }
}
