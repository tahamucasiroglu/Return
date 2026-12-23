#pragma warning disable CS1591
using System;
using Return.Abstract;
using Return.Base;
using Return.Context;
using Return.Hooks;

namespace Return.Concrete;

/// <summary>
/// [TR] Başarılı durumları temsil eden sealed record. Status her zaman true. Devralınamaz.
/// <para></para>
/// [EN] Sealed record representing success states. Status is always true. Cannot be inherited.
/// </summary>
public sealed record SuccessReturn : Base.Return
{
	public override Severity Severity => Severity.Success;

	public SuccessReturn(string? message, Exception? exception)
		: base(true, message, exception, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public SuccessReturn(Exception? exception)
		: base(true, null, exception, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public SuccessReturn(string? message)
		: base(true, message, null, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public SuccessReturn()
		: base(true, null, null, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public SuccessReturn(int? errorCode, string? message, Exception? exception)
		: base(true, message, exception, errorCode, null)
	{ ReturnHooks.NotifyCreated(this); }

	public SuccessReturn(ReturnErrorCode errorCode, string? message = null, Exception? exception = null)
		: this((int)errorCode, message, exception) { }

	/// <summary>
	/// [TR] Bütün alanları tek seferde alır, böylece hook sonucu eksiksiz görür.
	/// notify false ise bu sonuç daha önce bildirilmiş bir sonucun devamıdır.
	/// <para></para>
	/// [EN] Takes every field at once so the hook sees the complete result.
	/// notify is false when this result continues one that was already reported.
	/// </summary>
	internal SuccessReturn(string? message, Exception? exception, int? errorCode, ReturnContext? context, bool notify)
		: base(true, message, exception, errorCode, context)
	{ if (notify) ReturnHooks.NotifyCreated(this); }
}
