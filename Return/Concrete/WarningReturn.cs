using System;
using Return.Abstract;
using Return.Base;
using Return.Hooks;

namespace Return.Concrete;

/// <summary>
/// [TR] Başarılı ancak uyarı içeren durumları temsil eden record. Status her zaman true.
/// İşlem başarılıdır ama dikkat gerektiren bir durum vardır.
/// <para></para>
/// [EN] Record representing success states with a warning. Status is always true.
/// The operation succeeded but there is a condition that requires attention.
/// </summary>
public sealed record WarningReturn : Base.Return
{
	/// <summary>
	/// [TR] Sonucun önem seviyesi. Her zaman Warning.
	/// <para></para>
	/// [EN] Severity of the result. Always Warning.
	/// </summary>
	public override Severity Severity => Severity.Warning;

	/// <summary>
	/// [TR] Hem mesaj hem de exception içeren bir WarningReturn oluşturur.
	/// <para></para>
	/// [EN] Creates a WarningReturn containing both a message and an exception.
	/// </summary>
	public WarningReturn(string? message, Exception? exception)
		: base(true, message, exception)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Sadece exception içeren bir WarningReturn oluşturur (mesaj null).
	/// <para></para>
	/// [EN] Creates a WarningReturn containing only an exception (message is null).
	/// </summary>
	public WarningReturn(Exception? exception)
		: base(true, null, exception)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Sadece mesaj içeren bir WarningReturn oluşturur (exception null).
	/// <para></para>
	/// [EN] Creates a WarningReturn containing only a message (exception is null).
	/// </summary>
	public WarningReturn(string? message)
		: base(true, message, null)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Mesaj veya exception bilgisi olmadan bir WarningReturn oluşturur.
	/// <para></para>
	/// [EN] Creates a WarningReturn without message or exception details.
	/// </summary>
	public WarningReturn()
		: base(true, null, null)
	{ ReturnHooks.NotifyCreated(this); }
}
