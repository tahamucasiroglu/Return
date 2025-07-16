namespace Return.Resources;

/// <summary>
/// Mesaj kaynakları / Message resources
/// </summary>
public static class Messages
{
    /// <summary>
    /// Türkçe mesajlar / Turkish messages
    /// </summary>
    public static class Turkish
    {
        // Genel mesajlar / General messages
        public const string Success = "İşlem başarılı";
        public const string Error = "İşlem başarısız";
        public const string UnknownError = "Bilinmeyen bir hata oluştu";
        public const string DataNotFound = "Veri bulunamadı";
        public const string DataIsNull = "Veri boş";
        
        // Doğrulama mesajları / Validation messages
        public const string ValidationError = "Doğrulama hatası";
        public const string RequiredField = "{0} alanı zorunludur";
        public const string InvalidFormat = "{0} alanı geçersiz formatta";
        public const string InvalidLength = "{0} alanı {1} ile {2} karakter arasında olmalıdır";
        public const string InvalidRange = "{0} değeri {1} ile {2} arasında olmalıdır";
        
        // Yetkilendirme mesajları / Authorization messages
        public const string Unauthorized = "Yetkilendirme gerekli";
        public const string Forbidden = "Bu işlem için yetkiniz yok";
        public const string TokenExpired = "Oturum süresi doldu";
        public const string InvalidCredentials = "Geçersiz kimlik bilgileri";
        
        // Veritabanı mesajları / Database messages
        public const string DatabaseError = "Veritabanı hatası";
        public const string DuplicateRecord = "Bu kayıt zaten mevcut";
        public const string RecordNotFound = "Kayıt bulunamadı";
        public const string SaveError = "Kayıt işlemi başarısız";
        public const string DeleteError = "Silme işlemi başarısız";
        public const string UpdateError = "Güncelleme işlemi başarısız";
        
        // Ağ mesajları / Network messages
        public const string NetworkError = "Ağ bağlantı hatası";
        public const string Timeout = "İstek zaman aşımına uğradı";
        public const string ServiceUnavailable = "Servis şu anda kullanılamıyor";
        public const string ExternalServiceError = "Dış servis hatası";
        
        // Dosya mesajları / File messages
        public const string FileNotFound = "Dosya bulunamadı";
        public const string FileUploadError = "Dosya yükleme hatası";
        public const string InvalidFileType = "Geçersiz dosya tipi";
        public const string FileSizeExceeded = "Dosya boyutu çok büyük";
        
        // Diğer mesajlar / Other messages
        public const string OperationCancelled = "İşlem iptal edildi";
        public const string RateLimitExceeded = "İstek limiti aşıldı";
        public const string ConfigurationError = "Konfigürasyon hatası";
        public const string NotImplemented = "Bu özellik henüz uygulanmadı";
    }
    
    /// <summary>
    /// İngilizce mesajlar / English messages
    /// </summary>
    public static class English
    {
        // General messages
        public const string Success = "Operation successful";
        public const string Error = "Operation failed";
        public const string UnknownError = "An unknown error occurred";
        public const string DataNotFound = "Data not found";
        public const string DataIsNull = "Data is null";
        
        // Validation messages
        public const string ValidationError = "Validation error";
        public const string RequiredField = "{0} field is required";
        public const string InvalidFormat = "{0} field has invalid format";
        public const string InvalidLength = "{0} field must be between {1} and {2} characters";
        public const string InvalidRange = "{0} value must be between {1} and {2}";
        
        // Authorization messages
        public const string Unauthorized = "Authentication required";
        public const string Forbidden = "You don't have permission for this operation";
        public const string TokenExpired = "Session has expired";
        public const string InvalidCredentials = "Invalid credentials";
        
        // Database messages
        public const string DatabaseError = "Database error";
        public const string DuplicateRecord = "This record already exists";
        public const string RecordNotFound = "Record not found";
        public const string SaveError = "Save operation failed";
        public const string DeleteError = "Delete operation failed";
        public const string UpdateError = "Update operation failed";
        
        // Network messages
        public const string NetworkError = "Network connection error";
        public const string Timeout = "Request timed out";
        public const string ServiceUnavailable = "Service is currently unavailable";
        public const string ExternalServiceError = "External service error";
        
        // File messages
        public const string FileNotFound = "File not found";
        public const string FileUploadError = "File upload error";
        public const string InvalidFileType = "Invalid file type";
        public const string FileSizeExceeded = "File size too large";
        
        // Other messages
        public const string OperationCancelled = "Operation cancelled";
        public const string RateLimitExceeded = "Rate limit exceeded";
        public const string ConfigurationError = "Configuration error";
        public const string NotImplemented = "This feature is not implemented yet";
    }
}