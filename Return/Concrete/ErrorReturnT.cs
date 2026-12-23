#pragma warning disable CS1591
using System;
using Return.Abstract;
using Return.Base;
using Return.Context;
using Return.Hooks;
using Return.Localization;

namespace Return.Concrete;

/// <summary>
/// [TR] Hata içeren, Data taşıyan IReturn&lt;T&gt; uygulaması. Status her zaman false.
/// <para></para>
/// [EN] IReturn&lt;T&gt; implementation that carries data with an error. Status is always false.
/// </summary>
public record ErrorReturn<T> : Return<T>
{
	public override Severity Severity => Severity.Error;

	public ErrorReturn(T? data, string? message, Exception? exception)
		: base(false, data, message, exception, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public ErrorReturn(string? message, Exception? exception)
		: base(false, default, message, exception, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public ErrorReturn(T? data, Exception? exception)
		: base(false, data, null, exception, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public ErrorReturn(T? data, string? message)
		: base(false, data, message, null, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public ErrorReturn(T? data)
		: base(false, data, null, null, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public ErrorReturn(Exception? exception)
		: base(false, default, null, exception, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public ErrorReturn()
		: base(false, default, null, null, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public ErrorReturn(ReturnErrorCode errorCode, string? message = null, Exception? exception = null)
		: base(false, default, ErrorMessageResolver.Resolve(message, (int)errorCode), exception, (int)errorCode, null)
	{ ReturnHooks.NotifyCreated(this); }

	/// <summary>
	/// [TR] Bütün alanları tek seferde alır, böylece hook sonucu eksiksiz görür.
	/// notify false ise bu sonuç daha önce bildirilmiş bir sonucun devamıdır.
	/// <para></para>
	/// [EN] Takes every field at once so the hook sees the complete result.
	/// notify is false when this result continues one that was already reported.
	/// </summary>
	internal ErrorReturn(T? data, string? message, Exception? exception, int? errorCode, ReturnContext? context, bool notify)
		: base(false, data, message, exception, errorCode, context)
	{ if (notify) ReturnHooks.NotifyCreated(this); }
}
