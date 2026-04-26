#pragma warning disable CS1591
using System;
using Return.Abstract;
using Return.Concrete;
using Return.Hooks;

namespace Return.Models;

/// <summary>
/// [TR] Veri dönmesi gerekirken veri gelmedi. Hata statüsünde NullData senaryosu.
/// <para></para>
/// [EN] Scenario where data was expected but none was returned. Represents a null-data error state.
/// </summary>
public sealed record NullDataError<T> : ErrorReturn<T>
{
	public override Severity Severity => Severity.Error;

	public NullDataError(string message = "", Exception? exception = null)
		: base(default(T), message, exception)
	{ ReturnHooks.NotifyCreated(this); }

	public NullDataError(IReturn ret)
		: base(ret.Message, ret.Exception)
	{ ReturnHooks.NotifyCreated(this); }
}
