using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Return.Enums;

namespace Return.Http;

/// <summary>
/// [TR] API yanıt modeli.
/// <para></para>
/// [EN] API response model.
/// </summary>
public class ApiResponse
{
    /// <summary>
    /// [TR] İşlem başarılı mı?
    /// <para></para>
    /// [EN] Is operation successful?
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; set; }
    
    /// <summary>
    /// [TR] Mesaj.
    /// <para></para>
    /// [EN] Message.
    /// </summary>
    [JsonPropertyName("message")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Message { get; set; }
    
    /// <summary>
    /// [TR] Hata kodu.
    /// <para></para>
    /// [EN] Error code.
    /// </summary>
    [JsonPropertyName("errorCode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ErrorCode { get; set; }
    
    /// <summary>
    /// [TR] HTTP durum kodu.
    /// <para></para>
    /// [EN] HTTP status code.
    /// </summary>
    [JsonPropertyName("statusCode")]
    public int StatusCode { get; set; }
    
    /// <summary>
    /// [TR] Zaman damgası.
    /// <para></para>
    /// [EN] Timestamp.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }
    
    /// <summary>
    /// [TR] İz kimliği.
    /// <para></para>
    /// [EN] Trace ID.
    /// </summary>
    [JsonPropertyName("traceId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TraceId { get; set; }
    
    /// <summary>
    /// [TR] Doğrulama hataları.
    /// <para></para>
    /// [EN] Validation errors.
    /// </summary>
    [JsonPropertyName("errors")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, List<string>>? Errors { get; set; }
    
    /// <summary>
    /// [TR] İşlem süresi (ms).
    /// <para></para>
    /// [EN] Duration (ms).
    /// </summary>
    [JsonPropertyName("duration")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? Duration { get; set; }
}

/// <summary>
/// [TR] Veri içeren API yanıt modeli.
/// <para></para>
/// [EN] API response model with data.
/// </summary>
public class ApiResponse<T> : ApiResponse
{
    /// <summary>
    /// [TR] Veri.
    /// <para></para>
    /// [EN] Data.
    /// </summary>
    [JsonPropertyName("data")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public T? Data { get; set; }
}