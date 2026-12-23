#pragma warning disable CS1591
using System;
using Return.Abstract;
using Return.Concrete;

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
	{ }

	public NullDataError(IReturn ret)
		: base(default, ret.Message, ret.Exception, ret.ErrorCode, ret.Context, notify: true)
	{ }
}
