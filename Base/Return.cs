using Return.Abstract;
using Return.Enums;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Return.Base
{
    /// <summary>
    /// [TR] IReturn temel uygulaması. Status/Message/Exception içerir.
    /// <para></para>
    /// [EN] Base implementation of IReturn. Contains Status, Message, and Exception.
    /// </summary>
    public record Return : IReturn
    {
        /// <summary>
        /// [TR] Yeni bir Return nesnesi oluşturur.
        /// <para></para>
        /// [EN] Creates a new Return instance.
        /// </summary>
        /// <param name="status">
        /// [TR] İşlemin başarılı olup olmadığını belirtir.
        /// <para></para>
        /// [EN] Indicates whether the operation was successful.
        /// </param>
        /// <param name="message">
        /// [TR] Hata mesajı. İşlem başarılıysa null olabilir.
        /// <para></para>
        /// [EN] Error message. Can be null if the operation succeeded.
        /// </param>
        /// <param name="exception">
        /// [TR] Hata oluştuysa ilgili Exception; aksi halde null olabilir.
        /// <para></para>
        /// [EN] Exception instance if an error occurred; otherwise null.
        /// </param>
        public Return(bool status, string? message, Exception? exception)
        {
            Status = status;
            Message = message;
            Exception = exception;
            Timestamp = DateTime.UtcNow;
            ErrorCategory = ErrorCategory.Unknown;
        }

        /// <summary>
        /// [TR] İşlemin başarılı olup olmadığını belirtir.
        /// <para></para>
        /// [EN] Indicates whether the operation was successful.
        /// </summary>
        [JsonPropertyName("status")]
        public bool Status { get; init; }

        /// <summary>
        /// [TR] Başarısızsa hata mesajı; başarılıysa null olabilir.
        /// <para></para>
        /// [EN] Error message when the operation fails; can be null when successful.
        /// </summary>
        [JsonPropertyName("message")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Message { get; init; }

        /// <summary>
        /// [TR] Hata oluştuysa ilgili Exception; aksi halde null olabilir.
        /// <para></para>
        /// [EN] Exception instance if an error occurred; otherwise null.
        /// </summary>
        [JsonIgnore]
        public Exception? Exception { get; init; }
        
        /// <summary>
        /// [TR] HTTP durum kodu.
        /// <para></para>
        /// [EN] HTTP status code.
        /// </summary>
        [JsonPropertyName("httpStatusCode")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public HttpStatusCode? HttpStatusCode { get; init; }
        
        /// <summary>
        /// [TR] Hata kodu.
        /// <para></para>
        /// [EN] Error code.
        /// </summary>
        [JsonPropertyName("errorCode")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? ErrorCode { get; init; }
        
        /// <summary>
        /// [TR] Hata kategorisi.
        /// <para></para>
        /// [EN] Error category.
        /// </summary>
        [JsonPropertyName("errorCategory")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ErrorCategory ErrorCategory { get; init; }
        
        /// <summary>
        /// [TR] Doğrulama hataları.
        /// <para></para>
        /// [EN] Validation errors.
        /// </summary>
        [JsonPropertyName("validationErrors")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Dictionary<string, List<string>>? ValidationErrors { get; init; }
        
        /// <summary>
        /// [TR] Zaman damgası.
        /// <para></para>
        /// [EN] Timestamp.
        /// </summary>
        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; init; }
        
        /// <summary>
        /// [TR] İz kimliği.
        /// <para></para>
        /// [EN] Trace identifier.
        /// </summary>
        [JsonPropertyName("traceId")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? TraceId { get; init; }
        
        /// <summary>
        /// [TR] Kaynak bilgisi (method/class).
        /// <para></para>
        /// [EN] Source information (method/class).
        /// </summary>
        [JsonPropertyName("source")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Source { get; init; }
        
        /// <summary>
        /// [TR] İşlem süresi (milisaniye).
        /// <para></para>
        /// [EN] Operation duration (milliseconds).
        /// </summary>
        [JsonPropertyName("duration")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public long? Duration { get; init; }
        
        /// <summary>
        /// [TR] Ek metadata.
        /// <para></para>
        /// [EN] Additional metadata.
        /// </summary>
        [JsonPropertyName("metadata")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Dictionary<string, object>? Metadata { get; init; }
    }
}