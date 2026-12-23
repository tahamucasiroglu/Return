#pragma warning disable CS1591
using System;
using System.Diagnostics.CodeAnalysis;
using Return.Abstract;
using Return.Context;

namespace Return.Base;

/// <summary>
/// [TR] IReturn&lt;T&gt; uygulaması. T tipi Data içerir.
/// <para></para>
/// [EN] Implementation of IReturn&lt;T&gt;. Contains Data of type T.
/// </summary>
public record Return<T> : Return, IReturn<T>
{
	public Return(bool status, T? data, string? message, Exception? exception, int? errorCode = null, ReturnContext? context = null)
		: base(status, message, exception, errorCode, context)
	{
		Data = data;
	}

	public T? Data { get; init; }

	[MemberNotNullWhen(false, nameof(Data))]
	public bool IsDataNull => Data is null;

	[MemberNotNullWhen(true, nameof(Data))]
	public bool IsDataNotNull => Data is not null;

	[MemberNotNullWhen(true, nameof(Data))]
	public bool CheckStatusAndData => Status && IsDataNotNull;
}
