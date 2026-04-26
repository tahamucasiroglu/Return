using System;
using Return.Abstract;

namespace Return.Base;

/// <summary>
/// [TR] IReturn&lt;T&gt; uygulaması. T tipi Data içerir. Property tabanlı null kontrolü sağlar.
/// <para></para>
/// [EN] Implementation of IReturn&lt;T&gt;. Contains Data of type T. Provides property-based null checks.
/// </summary>
/// <typeparam name="T">
/// [TR] Dönen veri tipi.
/// <para></para>
/// [EN] The type of the returned data.
/// </typeparam>
public record Return<T> : Return, IReturn<T>
{
	/// <summary>
	/// [TR] Yeni bir Return&lt;T&gt; nesnesi oluşturur.
	/// <para></para>
	/// [EN] Creates a new Return&lt;T&gt; instance.
	/// </summary>
	/// <param name="status">
	/// [TR] İşlemin başarılı olup olmadığını belirtir.
	/// <para></para>
	/// [EN] Indicates whether the operation was successful.
	/// </param>
	/// <param name="data">
	/// [TR] Dönülen veri. Eğer null ise IsDataNull/IsDataNotNull kullanarak kontrol edin.
	/// <para></para>
	/// [EN] The returned data. If null, use IsDataNull/IsDataNotNull to check.
	/// </param>
	/// <param name="message">
	/// [TR] Hata veya bilgi mesajı. Null olabilir.
	/// <para></para>
	/// [EN] Error or informational message. Can be null.
	/// </param>
	/// <param name="exception">
	/// [TR] Hata oluştuysa ilgili Exception; aksi halde null.
	/// <para></para>
	/// [EN] Exception instance if an error occurred; otherwise null.
	/// </param>
	public Return(bool status, T? data, string? message, Exception? exception)
		: base(status, message, exception)
	{
		Data = data;
	}

	/// <summary>
	/// [TR] Dönülen veri.
	/// <para></para>
	/// [EN] The returned data.
	/// </summary>
	public T? Data { get; init; }

	/// <summary>
	/// [TR] Data null ise true döner. Property olarak erişim, metot çağrısından daha performanslıdır.
	/// <para></para>
	/// [EN] Returns true if Data is null. Property access is more performant than method call.
	/// </summary>
	public bool IsDataNull => Data is null;

	/// <summary>
	/// [TR] Data null değilse true döner. Property olarak erişim, metot çağrısından daha performanslıdır.
	/// <para></para>
	/// [EN] Returns true if Data is not null. Property access is more performant than method call.
	/// </summary>
	public bool IsDataNotNull => Data is not null;

	/// <summary>
	/// [TR] Status true ve Data null değilse true döner.
	/// <para></para>
	/// [EN] Returns true if Status is true and Data is not null.
	/// </summary>
	public bool CheckStatusAndData => Status && IsDataNotNull;
}
