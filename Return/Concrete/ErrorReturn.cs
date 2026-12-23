#pragma warning disable CS1591
using System;
using Return.Abstract;
using Return.Base;
using Return.Context;
using Return.Hooks;
using Return.Localization;

namespace Return.Concrete;

/// <summary>
/// [TR] Hatalı durumları temsil eden sealed record. Status her zaman false. Devralınamaz.
/// <para></para>
/// [EN] Sealed record representing error states. Status is always false. Cannot be inherited.
/// </summary>
public sealed record ErrorReturn : Base.Return
{
	public override Severity Severity => Severity.Error;

	public ErrorReturn(string? message, Exception? exception)
		: base(false, message, exception, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public ErrorReturn(Exception? exception)
		: base(false, null, exception, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public ErrorReturn(string? message)
		: base(false, message, null, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public ErrorReturn()
		: base(false, null, null, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public ErrorReturn(int? errorCode, string? message, Exception? exception)
		: base(false, ErrorMessageResolver.Resolve(message, errorCode), exception, errorCode, null)
	{ ReturnHooks.NotifyCreated(this); }

	public ErrorReturn(ReturnErrorCode errorCode, string? message = null, Exception? exception = null)
		: this((int)errorCode, message, exception) { }

	public ErrorReturn(ReturnErrorCode errorCode)
		: this((int)errorCode, null, null) { }

	/// <summary>
	/// [TR] Bütün alanları tek seferde alır, böylece hook sonucu eksiksiz görür.
	/// notify false ise bu sonuç daha önce bildirilmiş bir sonucun devamıdır.
	/// <para></para>
	/// [EN] Takes every field at once so the hook sees the complete result.
	/// notify is false when this result continues one that was already reported.
	/// </summary>
	internal ErrorReturn(string? message, Exception? exception, int? errorCode, ReturnContext? context, bool notify)
		: base(false, message, exception, errorCode, context)
	{ if (notify) ReturnHooks.NotifyCreated(this); }
}
