using System;
using Return.Abstract;
using Return.Base;
using Return.Hooks;

namespace Return.Concrete;

/// <summary>
/// [TR] Başarılı ancak uyarı içeren, Data taşıyan IReturn&lt;T&gt; uygulaması. Status her zaman true.
/// <para></para>
/// [EN] IReturn&lt;T&gt; implementation that carries data with a warning. Status is always true.
/// </summary>
/// <typeparam name="T">
/// [TR] Data tipi.
/// <para></para>
/// [EN] The type of the data.
/// </typeparam>
public record WarningReturn<T> : Return<T>
{
	/// <summary>
	/// [TR] Sonucun önem seviyesi. Her zaman Warning.
	/// <para></para>
	/// [EN] Severity of the result. Always Warning.
	/// </summary>
	public override Severity Severity => Severity.Warning;

	/// <summary>
	/// [TR] Hem data hem mesaj hem de exception içeren bir WarningReturn oluşturur.
	/// <para></para>
	/// [EN] Creates a WarningReturn containing data, message, and exception.
	/// </summary>
	public WarningReturn(T? data, string? message, Exception? exception)
		: base(true, data, message, exception)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Sadece mesaj ve exception içeren bir WarningReturn oluşturur (data varsayılan değerde).
	/// <para></para>
	/// [EN] Creates a WarningReturn containing only message and exception (data is default).
	/// </summary>
	public WarningReturn(string? message, Exception? exception)
		: base(true, default, message, exception)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Hem data hem exception içeren bir WarningReturn oluşturur (mesaj null).
	/// <para></para>
	/// [EN] Creates a WarningReturn containing data and exception (message is null).
	/// </summary>
	public WarningReturn(T? data, Exception? exception)
		: base(true, data, null, exception)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Hem data hem mesaj içeren bir WarningReturn oluşturur (exception null).
	/// <para></para>
	/// [EN] Creates a WarningReturn containing data and message (exception is null).
	/// </summary>
	public WarningReturn(T? data, string? message)
		: base(true, data, message, null)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Sadece data içeren bir WarningReturn oluşturur (mesaj ve exception null).
	/// <para></para>
	/// [EN] Creates a WarningReturn containing only data (message and exception are null).
	/// </summary>
	public WarningReturn(T? data)
		: base(true, data, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Mesaj ve exception bilgisi olmadan bir WarningReturn oluşturur.
	/// <para></para>
	/// [EN] Creates a WarningReturn without message or exception details.
	/// </summary>
	public WarningReturn()
		: base(true, default, null, null)
	{ ReturnHooks.NotifyCreated(this); }
}
