namespace Return.Enums;

/// <summary>
/// Hata kategorileri / Error categories
/// </summary>
public enum ErrorCategory
{
    /// <summary>
    /// Bilinmeyen hata / Unknown error
    /// </summary>
    Unknown = 0,
    
    /// <summary>
    /// Doğrulama hatası / Validation error
    /// </summary>
    Validation = 1,
    
    /// <summary>
    /// İş kuralı hatası / Business rule error
    /// </summary>
    Business = 2,
    
    /// <summary>
    /// Yetkilendirme hatası / Authentication error
    /// </summary>
    Authentication = 3,
    
    /// <summary>
    /// Yetki hatası / Authorization error
    /// </summary>
    Authorization = 4,
    
    /// <summary>
    /// Kaynak bulunamadı hatası / Resource not found error
    /// </summary>
    NotFound = 5,
    
    /// <summary>
    /// Çakışma hatası / Conflict error
    /// </summary>
    Conflict = 6,
    
    /// <summary>
    /// Sistem hatası / System error
    /// </summary>
    System = 7,
    
    /// <summary>
    /// Ağ hatası / Network error
    /// </summary>
    Network = 8,
    
    /// <summary>
    /// Veritabanı hatası / Database error
    /// </summary>
    Database = 9,
    
    /// <summary>
    /// Dış servis hatası / External service error
    /// </summary>
    ExternalService = 10,
    
    /// <summary>
    /// Dosya işlem hatası / File operation error
    /// </summary>
    FileOperation = 11,
    
    /// <summary>
    /// Konfigürasyon hatası / Configuration error
    /// </summary>
    Configuration = 12,
    
    /// <summary>
    /// Limit aşımı hatası / Rate limit error
    /// </summary>
    RateLimit = 13,
    
    /// <summary>
    /// Zaman aşımı hatası / Timeout error
    /// </summary>
    Timeout = 14
}