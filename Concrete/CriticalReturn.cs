using System;
using Return.Abstract;
using Return.Base;
using Return.Hooks;

namespace Return.Concrete;

/// <summary>
/// [TR] Kritik hata durumlarını temsil eden sealed record. Status her zaman false.
/// Sistemsel düzeyde ciddi başarısızlıklar için kullanılır (DB bağlantı kaybı, authentication failure vb.).
/// <para></para>
/// [EN] Sealed record representing critical error states. Status is always false.
/// Used for severe system-level failures (DB connection loss, authentication failure, etc.).
/// </summary>
public sealed record CriticalReturn : Base.Return
{
	/// <summary>
	/// [TR] Sonucun önem seviyesi. Her zaman Critical.
	/// <para></para>
	/// [EN] Severity of the result. Always Critical.
	/// </summary>
	public override Severity Severity => Severity.Critical;

	/// <summary>
	/// [TR] Hem mesaj hem de exception içeren bir CriticalReturn oluşturur.
	/// <para></para>
	/// [EN] Creates a CriticalReturn containing both a message and an exception.
	/// </summary>
	public CriticalReturn(string? message, Exception? exception)
		: base(false, message, exception)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Sadece Exception içeren bir CriticalReturn oluşturur.
	/// <para></para>
	/// [EN] Creates a CriticalReturn containing only an exception.
	/// </summary>
	public CriticalReturn(Exception? exception)
		: base(false, null, exception)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Sadece mesaj içeren bir CriticalReturn oluşturur.
	/// <para></para>
	/// [EN] Creates a CriticalReturn containing only a message.
	/// </summary>
	public CriticalReturn(string? message)
		: base(false, message, null)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Mesaj veya Exception bilgisi olmadan bir CriticalReturn oluşturur.
	/// <para></para>
	/// [EN] Creates a CriticalReturn without message or exception details.
	/// </summary>
	public CriticalReturn()
		: base(false, null, null)
	{ ReturnHooks.NotifyCreated(this); }
}
