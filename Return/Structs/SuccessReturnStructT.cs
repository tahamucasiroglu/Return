using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Return.Abstract;
using Return.Context;

namespace Return.Structs;

/// <summary>
/// [TR] Başarılı durumları taşıyan, Data içeren readonly record struct. Heap allocation yok.
/// Status her zaman true. Property tabanlı null kontrolü AggressiveInlining ile optimize edilmiştir.
/// <para></para>
/// [EN] Readonly record struct carrying data for success states. Zero heap allocation.
/// Status is always true. Property-based null checks optimized with AggressiveInlining.
/// </summary>
/// <typeparam name="T">
/// [TR] Data tipi.
/// <para></para>
/// [EN] The type of the data.
/// </typeparam>
public readonly record struct SuccessReturnStruct<T>(
	T? Data = default,
	string? Message = null,
	[property: JsonIgnore] Exception? Exception = null,
	bool Status = true,
	int? ErrorCode = null,
	ReturnContext? Context = null) : IReturn<T>, IContextCarrier
{
	/// <summary>
	/// [TR] Varsayılan değerlerle bir SuccessReturnStruct&lt;T&gt; oluşturur. Status true olur.
	/// <para></para>
	/// [EN] Creates a SuccessReturnStruct&lt;T&gt; with default values. Status is true.
	/// </summary>
	// Bu kurucu olmadan new(), birincil kurucuyu çağırmaz; default değer döner ve Status false kalır.
	public SuccessReturnStruct() : this(default, null, null, true, null, null)
	{
	}

	/// <summary>
	/// [TR] Sonucun önem seviyesi. Success; Status false ise (ör. default değer) Error.
	/// <para></para>
	/// [EN] Severity of the result. Success, or Error when Status is false (e.g. a default value).
	/// </summary>
	public Severity Severity => Status ? Severity.Success : Severity.Error;

	/// <summary>
	/// [TR] Data null ise true döner.
	/// <para></para>
	/// [EN] Returns true if Data is null.
	/// </summary>
	[MemberNotNullWhen(false, nameof(Data))]
	public bool IsDataNull => Data is null;

	/// <summary>
	/// [TR] Data null değilse true döner.
	/// <para></para>
	/// [EN] Returns true if Data is not null.
	/// </summary>
	[MemberNotNullWhen(true, nameof(Data))]
	public bool IsDataNotNull => Data is not null;

	/// <summary>
	/// [TR] Status true ve Data null değilse true döner.
	/// <para></para>
	/// [EN] Returns true if Status is true and Data is not null.
	/// </summary>
	[MemberNotNullWhen(true, nameof(Data))]
	public bool CheckStatusAndData => Status && IsDataNotNull;

	/// <summary>
	/// [TR] T tipinden SuccessReturnStruct&lt;T&gt; tipine örtük dönüşüm sağlar.
	/// <para></para>
	/// [EN] Provides implicit conversion from T to SuccessReturnStruct&lt;T&gt;.
	/// </summary>
	public static implicit operator SuccessReturnStruct<T>(T? data) => new(data);

	IReturn IContextCarrier.WithContextCore(ReturnContext context) => this with { Context = context };
}
