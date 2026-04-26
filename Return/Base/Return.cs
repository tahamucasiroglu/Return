#pragma warning disable CS1591
using System;
using Return.Abstract;
using Return.Context;

namespace Return.Base;

/// <summary>
/// [TR] IReturn temel uygulaması.
/// <para></para>
/// [EN] Base implementation of IReturn.
/// </summary>
public record Return(bool Status, string? Message, Exception? Exception, int? ErrorCode, ReturnContext? Context) : IReturn
{
	public virtual Severity Severity => Status ? Severity.Success : Severity.Error;
}
