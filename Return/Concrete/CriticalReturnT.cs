using System;
using Return.Abstract;
using Return.Base;
using Return.Hooks;

namespace Return.Concrete;

/// <summary>
/// [TR] Kritik hata içeren, Data taşıyan IReturn&lt;T&gt; uygulaması. Status her zaman false.
/// Sistemsel düzeyde ciddi başarısızlıklar için kullanılır.
/// <para></para>
/// [EN] IReturn&lt;T&gt; implementation that carries data with a critical error. Status is always false.
/// Used for severe system-level failures.
/// </summary>
/// <typeparam name="T">
/// [TR] Data tipi.
/// <para></para>
/// [EN] The type of the data.
/// </typeparam>
public record CriticalReturn<T> : Return<T>
{
	/// <summary>
	/// [TR] Sonucun önem seviyesi. Her zaman Critical.
	/// <para></para>
	/// [EN] Severity of the result. Always Critical.
	/// </summary>
	public override Severity Severity => Severity.Critical;

	/// <summary>
	/// [TR] Hem data hem mesaj hem de exception içeren bir CriticalReturn oluşturur.
	/// <para></para>
	/// [EN] Creates a CriticalReturn containing data, message, and exception.
	/// </summary>
	public CriticalReturn(T? data, string? message, Exception? exception)
		: base(false, data, message, exception)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Sadece mesaj ve exception içeren bir CriticalReturn oluşturur (data varsayılan değerde).
	/// <para></para>
	/// [EN] Creates a CriticalReturn containing only message and exception (data is default).
	/// </summary>
	public CriticalReturn(string? message, Exception? exception)
		: base(false, default, message, exception)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Hem data hem exception içeren bir CriticalReturn oluşturur (mesaj null).
	/// <para></para>
	/// [EN] Creates a CriticalReturn containing data and exception (message is null).
	/// </summary>
	public CriticalReturn(T? data, Exception? exception)
		: base(false, data, null, exception)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Hem data hem mesaj içeren bir CriticalReturn oluşturur (exception null).
	/// <para></para>
	/// [EN] Creates a CriticalReturn containing data and message (exception is null).
	/// </summary>
	public CriticalReturn(T? data, string? message)
		: base(false, data, message, null)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Sadece data içeren bir CriticalReturn oluşturur (mesaj ve exception null).
	/// <para></para>
	/// [EN] Creates a CriticalReturn containing only data (message and exception are null).
	/// </summary>
	public CriticalReturn(T? data)
		: base(false, data, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Mesaj ve exception bilgisi olmadan bir CriticalReturn oluşturur.
	/// <para></para>
	/// [EN] Creates a CriticalReturn without message or exception details.
	/// </summary>
	public CriticalReturn()
		: base(false, default, null, null)
	{ ReturnHooks.NotifyCreated(this); }
}
