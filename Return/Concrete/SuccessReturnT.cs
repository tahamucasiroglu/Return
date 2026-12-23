#pragma warning disable CS1591
using System;
using Return.Abstract;
using Return.Base;
using Return.Context;
using Return.Hooks;

namespace Return.Concrete;

/// <summary>
/// [TR] Başarılı durumları taşıyan, Data içeren IReturn&lt;T&gt; uygulaması. Status her zaman true.
/// <para></para>
/// [EN] IReturn&lt;T&gt; implementation that carries data for success states. Status is always true.
/// </summary>
public record SuccessReturn<T> : Return<T>
{
	public override Severity Severity => Severity.Success;

	public SuccessReturn(T? data, string? message, Exception? exception)
		: base(true, data, message, exception, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public SuccessReturn(string? message, Exception? exception)
		: base(true, default, message, exception, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public SuccessReturn(T? data, Exception? exception)
		: base(true, data, null, exception, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public SuccessReturn(T? data, string? message)
		: base(true, data, message, null, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public SuccessReturn(T? data)
		: base(true, data, null, null, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public SuccessReturn(Exception? exception)
		: base(true, default, null, exception, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public SuccessReturn()
		: base(true, default, null, null, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public SuccessReturn(T? data, ReturnErrorCode errorCode, string? message = null, Exception? exception = null)
		: base(true, data, message, exception, (int)errorCode, null)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] T tipinden SuccessReturn&lt;T&gt; tipine örtük dönüşüm sağlar.
	/// <para></para>
	/// [EN] Provides implicit conversion from T to SuccessReturn&lt;T&gt;.
	/// </summary>
	public static implicit operator SuccessReturn<T>(T? data) => new(data);

	/// <summary>
	/// [TR] Bütün alanları tek seferde alır, böylece hook sonucu eksiksiz görür.
	/// notify false ise bu sonuç daha önce bildirilmiş bir sonucun devamıdır.
	/// <para></para>
	/// [EN] Takes every field at once so the hook sees the complete result.
	/// notify is false when this result continues one that was already reported.
	/// </summary>
	internal SuccessReturn(T? data, string? message, Exception? exception, int? errorCode, ReturnContext? context, bool notify)
		: base(true, data, message, exception, errorCode, context)
	{ if (notify) ReturnHooks.NotifyCreated(this); }
}
