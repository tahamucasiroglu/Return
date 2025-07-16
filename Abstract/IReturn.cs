using System;
using System.Collections.Generic;
using Return.Enums;

namespace Return.Abstract
{
    /// <summary>
    /// [TR] Temel status/message/exception bilgisini tutan interface.
    /// <para></para>
    /// [EN] Interface that holds basic status, message, and exception information.
    /// </summary>
    public interface IReturn
    {
        /// <summary>
        /// [TR] İşlemin başarılı olup olmadığını belirtir.
        /// <para></para>
        /// [EN] Indicates whether the operation was successful.
        /// </summary>
        public bool Status { get; init; }

        /// <summary>
        /// [TR] Başarısızsa hata mesajı; başarılıysa null olabilir.
        /// <para></para>
        /// [EN] Error message when the operation fails; can be null when successful.
        /// </summary>
        public string? Message { get; init; }

        /// <summary>
        /// [TR] Hata oluştuysa ilgili Exception; aksi halde null olabilir.
        /// <para></para>
        /// [EN] Exception instance if an error occurred; otherwise null.
        /// </summary>
        public Exception? Exception { get; init; }
        
        /// <summary>
        /// [TR] HTTP durum kodu.
        /// <para></para>
        /// [EN] HTTP status code.
        /// </summary>
        public HttpStatusCode? HttpStatusCode { get; init; }
        
        /// <summary>
        /// [TR] Hata kodu.
        /// <para></para>
        /// [EN] Error code.
        /// </summary>
        public string? ErrorCode { get; init; }
        
        /// <summary>
        /// [TR] Hata kategorisi.
        /// <para></para>
        /// [EN] Error category.
        /// </summary>
        public ErrorCategory ErrorCategory { get; init; }
        
        /// <summary>
        /// [TR] Doğrulama hataları.
        /// <para></para>
        /// [EN] Validation errors.
        /// </summary>
        public Dictionary<string, List<string>>? ValidationErrors { get; init; }
        
        /// <summary>
        /// [TR] Zaman damgası.
        /// <para></para>
        /// [EN] Timestamp.
        /// </summary>
        public DateTime Timestamp { get; init; }
        
        /// <summary>
        /// [TR] İz kimliği.
        /// <para></para>
        /// [EN] Trace identifier.
        /// </summary>
        public string? TraceId { get; init; }
        
        /// <summary>
        /// [TR] Kaynak bilgisi (method/class).
        /// <para></para>
        /// [EN] Source information (method/class).
        /// </summary>
        public string? Source { get; init; }
        
        /// <summary>
        /// [TR] İşlem süresi (milisaniye).
        /// <para></para>
        /// [EN] Operation duration (milliseconds).
        /// </summary>
        public long? Duration { get; init; }
        
        /// <summary>
        /// [TR] Ek metadata.
        /// <para></para>
        /// [EN] Additional metadata.
        /// </summary>
        public Dictionary<string, object>? Metadata { get; init; }
    }
}
