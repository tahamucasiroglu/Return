#pragma warning disable CS1591
using System;
using System.Collections.Generic;

namespace Return.Context;

/// <summary>
/// [TR] IReturn icin ek baglam bilgisi. TraceId, Timestamp ve key-value metadata tasir.
/// <para></para>
/// [EN] Additional context for IReturn. Carries TraceId, Timestamp, and key-value metadata.
/// </summary>
public sealed class ReturnContext
{
	/// <summary>
	/// [TR] Istek takip ID'si. Null ise belirtilmemistir.
	/// <para></para>
	/// [EN] Request trace ID. Null means not specified.
	/// </summary>
	public string? TraceId { get; init; }

	/// <summary>
	/// [TR] Sonucun olusturulma zamani. Null ise belirtilmemistir.
	/// <para></para>
	/// [EN] Result creation timestamp. Null means not specified.
	/// </summary>
	public DateTime? Timestamp { get; init; }

	/// <summary>
	/// [TR] Key-value seklinde ek metadata.
	/// <para></para>
	/// [EN] Additional key-value metadata.
	/// </summary>
	public Dictionary<string, object> Metadata { get; init; } = new();

	/// <summary>
	/// [TR] Anahtara gore metadata degeri okur.
	/// <para></para>
	/// [EN] Reads metadata value by key.
	/// </summary>
	public object? this[string key] =>
		Metadata.TryGetValue(key, out var val) ? val : null;

	internal ReturnContext WithTraceId(string? traceId)
		=> new() { TraceId = traceId ?? Guid.NewGuid().ToString(), Timestamp = Timestamp, Metadata = new Dictionary<string, object>(Metadata) };

	internal ReturnContext WithTimestamp(DateTime? timestamp)
		=> new() { TraceId = TraceId, Timestamp = timestamp ?? DateTime.UtcNow, Metadata = new Dictionary<string, object>(Metadata) };

	internal ReturnContext WithMetadata(string key, object value)
	{
		var copy = new Dictionary<string, object>(Metadata) { [key] = value };
		return new() { TraceId = TraceId, Timestamp = Timestamp, Metadata = copy };
	}
}
