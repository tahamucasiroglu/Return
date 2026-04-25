using System;
using Return.Abstract;
using Return.Base;
using Return.Hooks;

namespace Return.Concrete;

/// <summary>
/// [TR] Hatalı durumları temsil eden sealed record. Status her zaman false. Devralınamaz.
/// <para></para>
/// [EN] Sealed record representing error states. Status is always false. Cannot be inherited.
/// </summary>
public sealed record ErrorReturn : Base.Return
{
	/// <summary>
	/// [TR] Sonucun önem seviyesi. Her zaman Error.
	/// <para></para>
	/// [EN] Severity of the result. Always Error.
	/// </summary>
	public override Severity Severity => Severity.Error;

	/// <summary>
	/// [TR] Hata mesajı ve/veya Exception içeren bir ErrorReturn oluşturur.
	/// <para></para>
	/// [EN] Creates an ErrorReturn containing a message and/or an exception.
	/// </summary>
	public ErrorReturn(string? message, Exception? exception)
		: base(false, message, exception)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Sadece Exception içeren bir ErrorReturn oluşturur.
	/// <para></para>
	/// [EN] Creates an ErrorReturn containing only an exception.
	/// </summary>
	public ErrorReturn(Exception? exception)
		: base(false, null, exception)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Sadece mesaj içeren bir ErrorReturn oluşturur.
	/// <para></para>
	/// [EN] Creates an ErrorReturn containing only a message.
	/// </summary>
	public ErrorReturn(string? message)
		: base(false, message, null)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Mesaj veya Exception bilgisi olmadan, yalnızca status = false olarak bir ErrorReturn oluşturur.
	/// <para></para>
	/// [EN] Creates an ErrorReturn with status = false, without message or exception details.
	/// </summary>
	public ErrorReturn()
		: base(false, null, null)
	{ ReturnHooks.NotifyCreated(this); }
}
