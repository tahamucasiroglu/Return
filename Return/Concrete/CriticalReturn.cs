#pragma warning disable CS1591
using System;
using Return.Abstract;
using Return.Base;
using Return.Context;
using Return.Hooks;
using Return.Localization;

namespace Return.Concrete;

/// <summary>
/// [TR] Kritik hata durumlarını temsil eden sealed record. Status her zaman false.
/// <para></para>
/// [EN] Sealed record representing critical error states. Status is always false.
/// </summary>
public sealed record CriticalReturn : Base.Return
{
	public override Severity Severity => Severity.Critical;

	public CriticalReturn(string? message, Exception? exception)
		: base(false, message, exception, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public CriticalReturn(Exception? exception)
		: base(false, null, exception, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public CriticalReturn(string? message)
		: base(false, message, null, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public CriticalReturn()
		: base(false, null, null, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public CriticalReturn(int? errorCode, string? message, Exception? exception)
		: base(false, ErrorMessageResolver.Resolve(message, errorCode), exception, errorCode, null)
	{ ReturnHooks.NotifyCreated(this); }

	public CriticalReturn(ReturnErrorCode errorCode, string? message = null, Exception? exception = null)
		: this((int)errorCode, message, exception) { }

	public CriticalReturn(ReturnErrorCode errorCode)
		: this((int)errorCode, null, null) { }

	/// <summary>
	/// [TR] Bütün alanları tek seferde alır, böylece hook sonucu eksiksiz görür.
	/// notify false ise bu sonuç daha önce bildirilmiş bir sonucun devamıdır.
	/// <para></para>
	/// [EN] Takes every field at once so the hook sees the complete result.
	/// notify is false when this result continues one that was already reported.
	/// </summary>
	internal CriticalReturn(string? message, Exception? exception, int? errorCode, ReturnContext? context, bool notify)
		: base(false, message, exception, errorCode, context)
	{ if (notify) ReturnHooks.NotifyCreated(this); }
}
