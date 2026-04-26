#pragma warning disable CS1591
using System;
using Return.Abstract;
using Return.Base;
using Return.Hooks;
using Return.Localization;

namespace Return.Concrete;

/// <summary>
/// [TR] Başarılı ancak uyarı içeren, Data taşıyan IReturn&lt;T&gt; uygulaması. Status her zaman true.
/// <para></para>
/// [EN] IReturn&lt;T&gt; implementation that carries data with a warning. Status is always true.
/// </summary>
public record WarningReturn<T> : Return<T>
{
	public override Severity Severity => Severity.Warning;

	public WarningReturn(T? data, string? message, Exception? exception)
		: base(true, data, message, exception, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public WarningReturn(string? message, Exception? exception)
		: base(true, default, message, exception, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public WarningReturn(T? data, Exception? exception)
		: base(true, data, null, exception, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public WarningReturn(T? data, string? message)
		: base(true, data, message, null, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public WarningReturn(T? data)
		: base(true, data, null, null, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public WarningReturn()
		: base(true, default, null, null, null, null)
	{ ReturnHooks.NotifyCreated(this); }

	public WarningReturn(ReturnErrorCode errorCode, string? message = null, Exception? exception = null)
		: base(true, default, ErrorMessageResolver.Resolve(message, (int)errorCode), exception, (int)errorCode, null)
	{ ReturnHooks.NotifyCreated(this); }
}
