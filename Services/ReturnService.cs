using System;
using Return.Configuration;
using Return.Enums;
using Return.Resources;

namespace Return.Services;

/// <summary>
/// [TR] Return servisi - merkezi yapılandırma ve yardımcı işlemler.
/// <para></para>
/// [EN] Return service - central configuration and helper operations.
/// </summary>
public static class ReturnService
{
    private static ReturnConfiguration _configuration = new();
    
    /// <summary>
    /// [TR] Mevcut konfigürasyon.
    /// <para></para>
    /// [EN] Current configuration.
    /// </summary>
    public static ReturnConfiguration Configuration => _configuration;
    
    /// <summary>
    /// [TR] Konfigürasyonu ayarlar.
    /// <para></para>
    /// [EN] Sets the configuration.
    /// </summary>
    public static void Configure(ReturnConfiguration configuration)
    {
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
    }
    
    /// <summary>
    /// [TR] Konfigürasyonu builder ile ayarlar.
    /// <para></para>
    /// [EN] Sets the configuration using builder.
    /// </summary>
    public static void Configure(Action<ReturnConfigurationBuilder> configure)
    {
        var builder = new ReturnConfigurationBuilder();
        configure(builder);
        _configuration = builder.Build();
    }
    
    /// <summary>
    /// [TR] Mesajı mevcut dil ayarına göre getirir.
    /// <para></para>
    /// [EN] Gets the message according to current language setting.
    /// </summary>
    public static string GetMessage(string turkishMessage, string englishMessage)
    {
        return _configuration.DefaultLanguage == Language.Turkish ? turkishMessage : englishMessage;
    }
    
    /// <summary>
    /// [TR] Standart hata mesajını getirir.
    /// <para></para>
    /// [EN] Gets standard error message.
    /// </summary>
    public static string GetErrorMessage(string errorCode)
    {
        return _configuration.DefaultLanguage == Language.Turkish
            ? $"Hata oluştu. Hata kodu: {errorCode}"
            : $"An error occurred. Error code: {errorCode}";
    }
    
    /// <summary>
    /// [TR] HTTP durum koduna göre mesaj döner.
    /// <para></para>
    /// [EN] Returns message based on HTTP status code.
    /// </summary>
    public static string GetHttpStatusMessage(HttpStatusCode statusCode)
    {
        return statusCode switch
        {
            HttpStatusCode.OK => GetMessage("İşlem başarılı", "Operation successful"),
            HttpStatusCode.Created => GetMessage("Kayıt oluşturuldu", "Record created"),
            HttpStatusCode.NoContent => GetMessage("İçerik yok", "No content"),
            HttpStatusCode.BadRequest => GetMessage("Hatalı istek", "Bad request"),
            HttpStatusCode.Unauthorized => GetMessage("Yetkilendirme gerekli", "Authentication required"),
            HttpStatusCode.Forbidden => GetMessage("Erişim reddedildi", "Access forbidden"),
            HttpStatusCode.NotFound => GetMessage("Kaynak bulunamadı", "Resource not found"),
            HttpStatusCode.Conflict => GetMessage("Çakışma tespit edildi", "Conflict detected"),
            HttpStatusCode.UnprocessableEntity => GetMessage("Doğrulama hatası", "Validation error"),
            HttpStatusCode.TooManyRequests => GetMessage("Çok fazla istek", "Too many requests"),
            HttpStatusCode.InternalServerError => GetMessage("Sunucu hatası", "Server error"),
            HttpStatusCode.ServiceUnavailable => GetMessage("Servis kullanılamıyor", "Service unavailable"),
            _ => GetMessage("Bilinmeyen durum", "Unknown status")
        };
    }
    
    /// <summary>
    /// [TR] Hata kategorisine göre mesaj döner.
    /// <para></para>
    /// [EN] Returns message based on error category.
    /// </summary>
    public static string GetErrorCategoryMessage(ErrorCategory category)
    {
        return category switch
        {
            ErrorCategory.Validation => GetMessage(Messages.Turkish.ValidationError, Messages.English.ValidationError),
            ErrorCategory.Business => GetMessage("İş kuralı hatası", "Business rule error"),
            ErrorCategory.Authentication => GetMessage(Messages.Turkish.Unauthorized, Messages.English.Unauthorized),
            ErrorCategory.Authorization => GetMessage(Messages.Turkish.Forbidden, Messages.English.Forbidden),
            ErrorCategory.NotFound => GetMessage(Messages.Turkish.RecordNotFound, Messages.English.RecordNotFound),
            ErrorCategory.Conflict => GetMessage("Çakışma hatası", "Conflict error"),
            ErrorCategory.System => GetMessage("Sistem hatası", "System error"),
            ErrorCategory.Network => GetMessage(Messages.Turkish.NetworkError, Messages.English.NetworkError),
            ErrorCategory.Database => GetMessage(Messages.Turkish.DatabaseError, Messages.English.DatabaseError),
            ErrorCategory.ExternalService => GetMessage(Messages.Turkish.ExternalServiceError, Messages.English.ExternalServiceError),
            ErrorCategory.FileOperation => GetMessage("Dosya işlem hatası", "File operation error"),
            ErrorCategory.Configuration => GetMessage(Messages.Turkish.ConfigurationError, Messages.English.ConfigurationError),
            ErrorCategory.RateLimit => GetMessage(Messages.Turkish.RateLimitExceeded, Messages.English.RateLimitExceeded),
            ErrorCategory.Timeout => GetMessage(Messages.Turkish.Timeout, Messages.English.Timeout),
            _ => GetMessage(Messages.Turkish.UnknownError, Messages.English.UnknownError)
        };
    }
}