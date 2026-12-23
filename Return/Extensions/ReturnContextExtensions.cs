#pragma warning disable CS1591
using System;
using System.Collections.Generic;
using Return.Abstract;
using Return.Context;

namespace Return.Extensions;

/// <summary>
/// [TR] IReturn uzerinde context/metadata islemleri icin genisleme metotlari.
/// <para></para>
/// [EN] Extension methods for context/metadata operations on IReturn.
/// </summary>
public static class ReturnContextExtensions
{
	/// <summary>
	/// [TR] Trace ID ekler. Null verilirse otomatik GUID olusturur.
	/// <para></para>
	/// [EN] Adds a trace ID. Auto-generates GUID if null.
	/// </summary>
	public static IReturn WithTraceId(this IReturn result, string? traceId = null)
	{
		var ctx = result.Context is null
			? new ReturnContext { TraceId = traceId ?? Guid.NewGuid().ToString() }
			: result.Context.WithTraceId(traceId);
		return ApplyContext(result, ctx);
	}

	/// <summary>
	/// [TR] Timestamp ekler. Null verilirse DateTime.UtcNow kullanilir.
	/// <para></para>
	/// [EN] Adds a timestamp. Uses DateTime.UtcNow if null.
	/// </summary>
	public static IReturn WithTimestamp(this IReturn result, DateTime? timestamp = null)
	{
		var ctx = result.Context is null
			? new ReturnContext { Timestamp = timestamp ?? DateTime.UtcNow }
			: result.Context.WithTimestamp(timestamp);
		return ApplyContext(result, ctx);
	}

	/// <summary>
	/// [TR] Key-value metadata ekler.
	/// <para></para>
	/// [EN] Adds key-value metadata.
	/// </summary>
	public static IReturn WithContext(this IReturn result, string key, object value)
	{
		var ctx = result.Context is null
			? new ReturnContext().WithMetadata(key, value)
			: result.Context.WithMetadata(key, value);
		return ApplyContext(result, ctx);
	}

	/// <summary>
	/// [TR] Trace ID ekler. Null verilirse otomatik GUID oluşturur. Sonuç IReturn&lt;T&gt; olarak kalır, veri zincirde kaybolmaz.
	/// <para></para>
	/// [EN] Adds a trace ID. Auto-generates a GUID if null. The result stays IReturn&lt;T&gt;, so the data is not lost along the chain.
	/// </summary>
	public static IReturn<T> WithTraceId<T>(this IReturn<T> result, string? traceId = null)
		=> (IReturn<T>)WithTraceId((IReturn)result, traceId);

	/// <summary>
	/// [TR] Timestamp ekler. Null verilirse DateTime.UtcNow kullanılır. Sonuç IReturn&lt;T&gt; olarak kalır, veri zincirde kaybolmaz.
	/// <para></para>
	/// [EN] Adds a timestamp. Uses DateTime.UtcNow if null. The result stays IReturn&lt;T&gt;, so the data is not lost along the chain.
	/// </summary>
	public static IReturn<T> WithTimestamp<T>(this IReturn<T> result, DateTime? timestamp = null)
		=> (IReturn<T>)WithTimestamp((IReturn)result, timestamp);

	/// <summary>
	/// [TR] Key-value metadata ekler. Sonuç IReturn&lt;T&gt; olarak kalır, veri zincirde kaybolmaz.
	/// <para></para>
	/// [EN] Adds key-value metadata. The result stays IReturn&lt;T&gt;, so the data is not lost along the chain.
	/// </summary>
	public static IReturn<T> WithContext<T>(this IReturn<T> result, string key, object value)
		=> (IReturn<T>)WithContext((IReturn)result, key, value);

	/// <summary>
	/// [TR] Trace ID'yi dondurur. Yoksa null.
	/// <para></para>
	/// [EN] Returns the trace ID. Null if not set.
	/// </summary>
	public static string? GetTraceId(this IReturn result)
		=> result.Context?.TraceId;

	/// <summary>
	/// [TR] Timestamp'i dondurur. Yoksa null.
	/// <para></para>
	/// [EN] Returns the timestamp. Null if not set.
	/// </summary>
	public static DateTime? GetTimestamp(this IReturn result)
		=> result.Context?.Timestamp;

	/// <summary>
	/// [TR] Anahtara gore metadata degerini dondurur. Yoksa null.
	/// <para></para>
	/// [EN] Returns metadata value by key. Null if not found.
	/// </summary>
	public static object? GetContext(this IReturn result, string key)
		=> result.Context?[key];

	/// <summary>
	/// [TR] JSON-friendly anonim obje dondurur. API response icin uygun.
	/// <para></para>
	/// [EN] Returns a JSON-friendly anonymous object. Suitable for API responses.
	/// </summary>
	public static Dictionary<string, object?> ToResponse(this IReturn result)
	{
		var dict = new Dictionary<string, object?>
		{
			["status"] = result.Status,
			["message"] = result.Message,
			["errorCode"] = result.ErrorCode,
			["severity"] = result.Severity.ToString()
		};

		if (result.Context is not null)
		{
			if (result.Context.TraceId is not null)
				dict["traceId"] = result.Context.TraceId;
			if (result.Context.Timestamp is not null)
				dict["timestamp"] = result.Context.Timestamp.Value.ToString("O");
			if (result.Context.Metadata.Count > 0)
				dict["context"] = new Dictionary<string, object>(result.Context.Metadata);
		}

		return dict;
	}

	/// <summary>
	/// [TR] IReturn{T} icin Data alanini da iceren JSON-friendly response dondurur.
	/// <para></para>
	/// [EN] Returns a JSON-friendly response including the Data field for IReturn{T}.
	/// </summary>
	public static Dictionary<string, object?> ToResponse<T>(this IReturn<T> result)
	{
		var dict = new Dictionary<string, object?>
		{
			["status"] = result.Status,
			["message"] = result.Message,
			["errorCode"] = result.ErrorCode,
			["severity"] = result.Severity.ToString(),
			["data"] = result.Data
		};

		if (result.Context is not null)
		{
			if (result.Context.TraceId is not null)
				dict["traceId"] = result.Context.TraceId;
			if (result.Context.Timestamp is not null)
				dict["timestamp"] = result.Context.Timestamp.Value.ToString("O");
			if (result.Context.Metadata.Count > 0)
				dict["context"] = new Dictionary<string, object>(result.Context.Metadata);
		}

		return dict;
	}

	private static IReturn ApplyContext(IReturn result, ReturnContext ctx)
	{
		return result switch
		{
			Base.Return r => r with { Context = ctx },
			IContextCarrier c => c.WithContextCore(ctx),
			_ => result // özel IReturn tipleri: kopyalamanın yolu bilinmediği için değişmeden döner
		};
	}
}
