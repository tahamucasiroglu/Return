#pragma warning disable CS1591
using System;
using System.Collections.Generic;
using System.Linq;

namespace Return.Context;

/// <summary>
/// [TR] IReturn icin ek baglam bilgisi. TraceId, Timestamp ve key-value metadata tasir.
/// <para></para>
/// [EN] Additional context for IReturn. Carries TraceId, Timestamp, and key-value metadata.
/// </summary>
public sealed class ReturnContext : IEquatable<ReturnContext>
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

	/// <summary>
	/// [TR] TraceId, Timestamp ve metadata içeriği aynıysa true. Metadata sırası önemsizdir.
	/// <para></para>
	/// [EN] True when TraceId, Timestamp and the metadata content are equal. Metadata order does not matter.
	/// </summary>
	public bool Equals(ReturnContext? other)
	{
		if (other is null) return false;
		if (ReferenceEquals(this, other)) return true;

		return TraceId == other.TraceId
			&& Timestamp == other.Timestamp
			&& MetadataEquals(Metadata, other.Metadata);
	}

	public override bool Equals(object? obj) => Equals(obj as ReturnContext);

	// Metadata sonradan değiştirilebildiği için özete girmez.
	public override int GetHashCode() => HashCode.Combine(TraceId, Timestamp);

	/// <summary>
	/// [TR] TraceId, Timestamp ve metadata anahtarları. Değerler hassas olabileceği için yazılmaz.
	/// <para></para>
	/// [EN] TraceId, Timestamp and the metadata keys. Values are left out because they may be sensitive.
	/// </summary>
	public override string ToString() =>
		$"{nameof(ReturnContext)} {{ TraceId = {TraceId}, Timestamp = {Timestamp:O}, Metadata = [{string.Join(", ", Metadata?.Keys.AsEnumerable() ?? Array.Empty<string>())}] }}";

	private static bool MetadataEquals(Dictionary<string, object>? left, Dictionary<string, object>? right)
	{
		if ((left?.Count ?? 0) != (right?.Count ?? 0)) return false;
		if (left is null || right is null) return true;

		return left.All(pair => right.TryGetValue(pair.Key, out var value) && Equals(pair.Value, value));
	}
}
