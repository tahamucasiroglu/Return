using System;
using Return.Abstract;
using Return.Base;
using Return.Hooks;

namespace Return.Concrete;

/// <summary>
/// [TR] Başarılı durumları taşıyan, Data içeren IReturn&lt;T&gt; uygulaması. Status her zaman true.
/// <para></para>
/// [EN] IReturn&lt;T&gt; implementation that carries data for success states. Status is always true.
/// </summary>
/// <typeparam name="T">
/// [TR] Data tipi.
/// <para></para>
/// [EN] The type of the data.
/// </typeparam>
public record SuccessReturn<T> : Return<T>
{
	/// <summary>
	/// [TR] Sonucun önem seviyesi. Her zaman Success.
	/// <para></para>
	/// [EN] Severity of the result. Always Success.
	/// </summary>
	public override Severity Severity => Severity.Success;

	/// <summary>
	/// [TR] Hem data hem mesaj hem de exception içeren bir SuccessReturn oluşturur.
	/// <para></para>
	/// [EN] Creates a SuccessReturn containing data, message, and exception.
	/// </summary>
	public SuccessReturn(T? data, string? message, Exception? exception)
		: base(true, data, message, exception)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Sadece mesaj ve exception içeren bir SuccessReturn oluşturur (data varsayılan değerde).
	/// <para></para>
	/// [EN] Creates a SuccessReturn containing only message and exception (data is default).
	/// </summary>
	public SuccessReturn(string? message, Exception? exception)
		: base(true, default, message, exception)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Hem data hem exception içeren bir SuccessReturn oluşturur (mesaj null).
	/// <para></para>
	/// [EN] Creates a SuccessReturn containing data and exception (message is null).
	/// </summary>
	public SuccessReturn(T? data, Exception? exception)
		: base(true, data, null, exception)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Hem data hem mesaj içeren bir SuccessReturn oluşturur (exception null).
	/// <para></para>
	/// [EN] Creates a SuccessReturn containing data and message (exception is null).
	/// </summary>
	public SuccessReturn(T? data, string? message)
		: base(true, data, message, null)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Sadece data içeren bir SuccessReturn oluşturur (mesaj ve exception null).
	/// <para></para>
	/// [EN] Creates a SuccessReturn containing only data (message and exception are null).
	/// </summary>
	public SuccessReturn(T? data)
		: base(true, data, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Sadece exception içeren bir SuccessReturn oluşturur (data ve mesaj null).
	/// <para></para>
	/// [EN] Creates a SuccessReturn containing only an exception (data and message are null).
	/// </summary>
	public SuccessReturn(Exception? exception)
		: base(true, default, null, exception)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Mesaj ve exception bilgisi olmadan, yalnızca status = true olarak bir SuccessReturn oluşturur.
	/// <para></para>
	/// [EN] Creates a SuccessReturn with status = true, without message or exception details.
	/// </summary>
	public SuccessReturn()
		: base(true, default, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] T tipinden SuccessReturn&lt;T&gt; tipine örtük dönüşüm sağlar.
	/// <para></para>
	/// [EN] Provides implicit conversion from T to SuccessReturn&lt;T&gt;.
	/// </summary>
	public static implicit operator SuccessReturn<T>(T? data) => new(data);
}
