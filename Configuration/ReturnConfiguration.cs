using Return.Enums;
using Microsoft.Extensions.Logging;

namespace Return.Configuration;

/// <summary>
/// Return kütüphanesi konfigürasyonu / Return library configuration
/// </summary>
public class ReturnConfiguration
{
    /// <summary>
    /// Varsayılan dil / Default language
    /// </summary>
    public Language DefaultLanguage { get; set; } = Language.English;
    
    /// <summary>
    /// Loglama etkin mi? / Is logging enabled?
    /// </summary>
    public bool EnableLogging { get; set; } = true;
    
    /// <summary>
    /// Hataları logla / Log errors
    /// </summary>
    public bool LogErrors { get; set; } = true;
    
    /// <summary>
    /// Başarılı işlemleri logla / Log successful operations
    /// </summary>
    public bool LogSuccess { get; set; } = false;
    
    /// <summary>
    /// Minimum log seviyesi / Minimum log level for success
    /// </summary>
    public Enums.LogLevel MinimumSuccessLogLevel { get; set; } = Enums.LogLevel.Information;
    
    /// <summary>
    /// Hata log seviyesi / Error log level
    /// </summary>
    public Enums.LogLevel ErrorLogLevel { get; set; } = Enums.LogLevel.Error;
    
    /// <summary>
    /// Zaman damgası ekle / Include timestamp
    /// </summary>
    public bool IncludeTimestamp { get; set; } = true;
    
    /// <summary>
    /// İz kimliği ekle / Include trace ID
    /// </summary>
    public bool IncludeTraceId { get; set; } = true;
    
    /// <summary>
    /// Kaynak bilgisi ekle / Include source info
    /// </summary>
    public bool IncludeSource { get; set; } = true;
    
    /// <summary>
    /// Exception detaylarını dahil et / Include exception details
    /// </summary>
    public bool IncludeExceptionDetails { get; set; } = true;
    
    /// <summary>
    /// Stack trace dahil et / Include stack trace
    /// </summary>
    public bool IncludeStackTrace { get; set; } = false;
    
    /// <summary>
    /// Performans ölçümü etkin / Enable performance tracking
    /// </summary>
    public bool EnablePerformanceTracking { get; set; } = false;
    
    /// <summary>
    /// Otomatik HTTP durum kodu eşleme / Auto HTTP status code mapping
    /// </summary>
    public bool AutoMapHttpStatusCode { get; set; } = true;
    
    /// <summary>
    /// Validation hatalarını otomatik topla / Auto collect validation errors
    /// </summary>
    public bool AutoCollectValidationErrors { get; set; } = true;
    
    /// <summary>
    /// JSON serileştirme ayarları / JSON serialization settings
    /// </summary>
    public JsonSettings JsonSettings { get; set; } = new();
    
    /// <summary>
    /// Logger instance
    /// </summary>
    internal ILogger? Logger { get; set; }
}

/// <summary>
/// JSON serileştirme ayarları / JSON serialization settings
/// </summary>
public class JsonSettings
{
    /// <summary>
    /// Null değerleri dahil et / Include null values
    /// </summary>
    public bool IncludeNullValues { get; set; } = false;
    
    /// <summary>
    /// Camel case kullan / Use camel case
    /// </summary>
    public bool UseCamelCase { get; set; } = true;
    
    /// <summary>
    /// Girintili çıktı / Indented output
    /// </summary>
    public bool Indented { get; set; } = false;
    
    /// <summary>
    /// Enum'ları string olarak serileştir / Serialize enums as strings
    /// </summary>
    public bool SerializeEnumsAsStrings { get; set; } = true;
}