using System;
using Return.Abstract;

namespace Return.Base;

/// <summary>
/// [TR] IReturn temel uygulaması. Status/Message/Exception/ErrorCode/Severity içerir.
/// <para></para>
/// [EN] Base implementation of IReturn. Contains Status, Message, Exception, ErrorCode, and Severity.
/// </summary>
public record Return(bool Status, string? Message, Exception? Exception, int? ErrorCode) : IReturn
{
	/// <summary>
	/// [TR] Sonucun önem seviyesi. Varsayılan olarak Status değerine göre belirlenir.
	/// <para></para>
	/// [EN] Severity of the result. Defaults based on the Status value.
	/// </summary>
	public virtual Severity Severity => Status ? Severity.Success : Severity.Error;
}
