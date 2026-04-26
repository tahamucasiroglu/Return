using System;
using Return.Abstract;
using Return.Base;
using Return.Hooks;

namespace Return.Concrete;

/// <summary>
/// [TR] Başarılı durumları temsil eden sealed record. Status her zaman true. Devralınamaz.
/// <para></para>
/// [EN] Sealed record representing success states. Status is always true. Cannot be inherited.
/// </summary>
public sealed record SuccessReturn : Base.Return
{
	/// <summary>
	/// [TR] Sonucun önem seviyesi. Her zaman Success.
	/// <para></para>
	/// [EN] Severity of the result. Always Success.
	/// </summary>
	public override Severity Severity => Severity.Success;

	/// <summary>
	/// [TR] Hem mesaj hem de exception içeren bir SuccessReturn oluşturur.
	/// <para></para>
	/// [EN] Creates a SuccessReturn containing both a message and an exception.
	/// </summary>
	public SuccessReturn(string? message, Exception? exception)
		: base(true, message, exception)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Sadece exception içeren bir SuccessReturn oluşturur (mesaj null).
	/// <para></para>
	/// [EN] Creates a SuccessReturn containing only an exception (message is null).
	/// </summary>
	public SuccessReturn(Exception? exception)
		: base(true, null, exception)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Sadece mesaj içeren bir SuccessReturn oluşturur (exception null).
	/// <para></para>
	/// [EN] Creates a SuccessReturn containing only a message (exception is null).
	/// </summary>
	public SuccessReturn(string? message)
		: base(true, message, null)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Mesaj veya exception bilgisi olmadan, yalnızca status = true olarak bir SuccessReturn oluşturur.
	/// <para></para>
	/// [EN] Creates a SuccessReturn with status = true, without message or exception details.
	/// </summary>
	public SuccessReturn()
		: base(true, null, null)
	{ ReturnHooks.NotifyCreated(this); }
}
