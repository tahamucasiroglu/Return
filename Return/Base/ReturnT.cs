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
	public Return(bool status, T? data, string? message, Exception? exception, int? errorCode = null)
		: base(status, message, exception, errorCode)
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
	/// [TR] Data null ise true döner.
	/// <para></para>
	/// [EN] Returns true if Data is null.
	/// </summary>
	public bool IsDataNull => Data is null;

	/// <summary>
	/// [TR] Data null değilse true döner.
	/// <para></para>
	/// [EN] Returns true if Data is not null.
	/// </summary>
	public bool IsDataNotNull => Data is not null;

	/// <summary>
	/// [TR] Status true ve Data null değilse true döner.
	/// <para></para>
	/// [EN] Returns true if Status is true and Data is not null.
	/// </summary>
	public bool CheckStatusAndData => Status && IsDataNotNull;
}
