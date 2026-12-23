#pragma warning disable CS1591
using System;
using Return.Abstract;
using Return.Base;
using Return.Context;
using Return.Hooks;
using Return.Localization;

namespace Return.Concrete;

/// <summary>
/// [TR] Başarılı ancak uyarı içeren durumları temsil eden record. Status her zaman true.
/// <para></para>
/// [EN] Record representing success states with a warning. Status is always true.
/// </summary>
public sealed record WarningReturn : Base.Return
{
	public override Severity Severity => Severity.Warning;

	public WarningReturn(string? message, Exception? exception)
		: base(true, message, exception, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public WarningReturn(Exception? exception)
		: base(true, null, exception, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public WarningReturn(string? message)
		: base(true, message, null, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public WarningReturn()
		: base(true, null, null, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public WarningReturn(int? errorCode, string? message, Exception? exception)
		: base(true, ErrorMessageResolver.Resolve(message, errorCode), exception, errorCode, null)
	{ ReturnHooks.NotifyCreated(this); }

	public WarningReturn(ReturnErrorCode errorCode, string? message = null, Exception? exception = null)
		: this((int)errorCode, message, exception) { }

	public WarningReturn(ReturnErrorCode errorCode)
		: this((int)errorCode, null, null) { }

	/// <summary>
	/// [TR] Bütün alanları tek seferde alır, böylece hook sonucu eksiksiz görür.
	/// notify false ise bu sonuç daha önce bildirilmiş bir sonucun devamıdır.
	/// <para></para>
	/// [EN] Takes every field at once so the hook sees the complete result.
	/// notify is false when this result continues one that was already reported.
	/// </summary>
	internal WarningReturn(string? message, Exception? exception, int? errorCode, ReturnContext? context, bool notify)
		: base(true, message, exception, errorCode, context)
	{ if (notify) ReturnHooks.NotifyCreated(this); }
}
