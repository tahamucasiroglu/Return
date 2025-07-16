namespace Return.Constants;

/// <summary>
/// [TR] Hata kodları sabitleri.
/// <para></para>
/// [EN] Error code constants.
/// </summary>
public static class ErrorCodes
{
    /// <summary>
    /// [TR] Genel hata kodları.
    /// <para></para>
    /// [EN] General error codes.
    /// </summary>
    public static class General
    {
        public const string UnknownError = "ERR001";
        public const string SystemError = "ERR002";
        public const string OperationCancelled = "ERR003";
        public const string NotImplemented = "ERR004";
        public const string InvalidOperation = "ERR005";
    }
    
    /// <summary>
    /// [TR] Doğrulama hata kodları.
    /// <para></para>
    /// [EN] Validation error codes.
    /// </summary>
    public static class Validation
    {
        public const string RequiredField = "VAL001";
        public const string InvalidFormat = "VAL002";
        public const string InvalidLength = "VAL003";
        public const string InvalidRange = "VAL004";
        public const string InvalidEmail = "VAL005";
        public const string InvalidPhone = "VAL006";
        public const string InvalidDate = "VAL007";
        public const string InvalidUrl = "VAL008";
        public const string DuplicateValue = "VAL009";
        public const string CustomValidation = "VAL010";
    }
    
    /// <summary>
    /// [TR] Yetkilendirme hata kodları.
    /// <para></para>
    /// [EN] Authorization error codes.
    /// </summary>
    public static class Authorization
    {
        public const string Unauthorized = "AUTH001";
        public const string Forbidden = "AUTH002";
        public const string TokenExpired = "AUTH003";
        public const string InvalidToken = "AUTH004";
        public const string InvalidCredentials = "AUTH005";
        public const string AccountLocked = "AUTH006";
        public const string AccountDisabled = "AUTH007";
        public const string PasswordExpired = "AUTH008";
        public const string TwoFactorRequired = "AUTH009";
        public const string SessionExpired = "AUTH010";
    }
    
    /// <summary>
    /// [TR] Veritabanı hata kodları.
    /// <para></para>
    /// [EN] Database error codes.
    /// </summary>
    public static class Database
    {
        public const string ConnectionError = "DB001";
        public const string QueryError = "DB002";
        public const string RecordNotFound = "DB003";
        public const string DuplicateRecord = "DB004";
        public const string SaveError = "DB005";
        public const string UpdateError = "DB006";
        public const string DeleteError = "DB007";
        public const string TransactionError = "DB008";
        public const string DeadlockError = "DB009";
        public const string ConstraintViolation = "DB010";
        public const string TimeoutError = "DB011";
        public const string ConcurrencyError = "DB012";
    }
    
    /// <summary>
    /// [TR] Ağ hata kodları.
    /// <para></para>
    /// [EN] Network error codes.
    /// </summary>
    public static class Network
    {
        public const string ConnectionError = "NET001";
        public const string Timeout = "NET002";
        public const string DnsError = "NET003";
        public const string SslError = "NET004";
        public const string ProxyError = "NET005";
        public const string ServiceUnavailable = "NET006";
        public const string RateLimitExceeded = "NET007";
        public const string RequestTooLarge = "NET008";
        public const string ResponseTooLarge = "NET009";
        public const string BadGateway = "NET010";
    }
    
    /// <summary>
    /// [TR] Dosya işlem hata kodları.
    /// <para></para>
    /// [EN] File operation error codes.
    /// </summary>
    public static class File
    {
        public const string FileNotFound = "FILE001";
        public const string AccessDenied = "FILE002";
        public const string DiskFull = "FILE003";
        public const string InvalidPath = "FILE004";
        public const string InvalidExtension = "FILE005";
        public const string FileTooLarge = "FILE006";
        public const string UploadError = "FILE007";
        public const string DownloadError = "FILE008";
        public const string CorruptedFile = "FILE009";
        public const string VirusDetected = "FILE010";
    }
    
    /// <summary>
    /// [TR] İş kuralı hata kodları.
    /// <para></para>
    /// [EN] Business rule error codes.
    /// </summary>
    public static class Business
    {
        public const string InvalidBusinessRule = "BUS001";
        public const string InsufficientBalance = "BUS002";
        public const string LimitExceeded = "BUS003";
        public const string ExpiredOffer = "BUS004";
        public const string InvalidStatus = "BUS005";
        public const string DependencyError = "BUS006";
        public const string WorkflowError = "BUS007";
        public const string PolicyViolation = "BUS008";
        public const string QuotaExceeded = "BUS009";
        public const string InvalidOperation = "BUS010";
    }
    
    /// <summary>
    /// [TR] Dış servis hata kodları.
    /// <para></para>
    /// [EN] External service error codes.
    /// </summary>
    public static class ExternalService
    {
        public const string ServiceError = "EXT001";
        public const string ServiceTimeout = "EXT002";
        public const string InvalidResponse = "EXT003";
        public const string AuthenticationError = "EXT004";
        public const string RateLimitError = "EXT005";
        public const string InvalidApiKey = "EXT006";
        public const string ServiceMaintenance = "EXT007";
        public const string VersionMismatch = "EXT008";
        public const string InvalidRequest = "EXT009";
        public const string DataSyncError = "EXT010";
    }
}