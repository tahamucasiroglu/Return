using System;
using Return.Enums;
using Microsoft.Extensions.Logging;

namespace Return.Configuration;

/// <summary>
/// [TR] Return konfigürasyon oluşturucu.
/// <para></para>
/// [EN] Return configuration builder.
/// </summary>
public class ReturnConfigurationBuilder
{
    private readonly ReturnConfiguration _configuration = new();
    
    /// <summary>
    /// [TR] Varsayılan dili ayarlar.
    /// <para></para>
    /// [EN] Sets the default language.
    /// </summary>
    public ReturnConfigurationBuilder WithDefaultLanguage(Language language)
    {
        _configuration.DefaultLanguage = language;
        return this;
    }
    
    /// <summary>
    /// [TR] Loglamayı etkinleştirir veya devre dışı bırakır.
    /// <para></para>
    /// [EN] Enables or disables logging.
    /// </summary>
    public ReturnConfigurationBuilder WithLogging(bool enable = true)
    {
        _configuration.EnableLogging = enable;
        return this;
    }
    
    /// <summary>
    /// [TR] Hata loglamasını yapılandırır.
    /// <para></para>
    /// [EN] Configures error logging.
    /// </summary>
    public ReturnConfigurationBuilder WithErrorLogging(bool enable = true, Enums.LogLevel level = Enums.LogLevel.Error)
    {
        _configuration.LogErrors = enable;
        _configuration.ErrorLogLevel = level;
        return this;
    }
    
    /// <summary>
    /// [TR] Başarı loglamasını yapılandırır.
    /// <para></para>
    /// [EN] Configures success logging.
    /// </summary>
    public ReturnConfigurationBuilder WithSuccessLogging(bool enable = true, Enums.LogLevel level = Enums.LogLevel.Information)
    {
        _configuration.LogSuccess = enable;
        _configuration.MinimumSuccessLogLevel = level;
        return this;
    }
    
    /// <summary>
    /// [TR] Zaman damgası eklemeyi yapılandırır.
    /// <para></para>
    /// [EN] Configures timestamp inclusion.
    /// </summary>
    public ReturnConfigurationBuilder WithTimestamp(bool include = true)
    {
        _configuration.IncludeTimestamp = include;
        return this;
    }
    
    /// <summary>
    /// [TR] İz kimliği eklemeyi yapılandırır.
    /// <para></para>
    /// [EN] Configures trace ID inclusion.
    /// </summary>
    public ReturnConfigurationBuilder WithTraceId(bool include = true)
    {
        _configuration.IncludeTraceId = include;
        return this;
    }
    
    /// <summary>
    /// [TR] Kaynak bilgisi eklemeyi yapılandırır.
    /// <para></para>
    /// [EN] Configures source information inclusion.
    /// </summary>
    public ReturnConfigurationBuilder WithSourceInfo(bool include = true)
    {
        _configuration.IncludeSource = include;
        return this;
    }
    
    /// <summary>
    /// [TR] Exception detaylarını eklemeyi yapılandırır.
    /// <para></para>
    /// [EN] Configures exception details inclusion.
    /// </summary>
    public ReturnConfigurationBuilder WithExceptionDetails(bool include = true, bool includeStackTrace = false)
    {
        _configuration.IncludeExceptionDetails = include;
        _configuration.IncludeStackTrace = includeStackTrace;
        return this;
    }
    
    /// <summary>
    /// [TR] Performans takibini yapılandırır.
    /// <para></para>
    /// [EN] Configures performance tracking.
    /// </summary>
    public ReturnConfigurationBuilder WithPerformanceTracking(bool enable = true)
    {
        _configuration.EnablePerformanceTracking = enable;
        return this;
    }
    
    /// <summary>
    /// [TR] HTTP durum kodu eşlemesini yapılandırır.
    /// <para></para>
    /// [EN] Configures HTTP status code mapping.
    /// </summary>
    public ReturnConfigurationBuilder WithHttpStatusCodeMapping(bool autoMap = true)
    {
        _configuration.AutoMapHttpStatusCode = autoMap;
        return this;
    }
    
    /// <summary>
    /// [TR] Validation hatalarının otomatik toplanmasını yapılandırır.
    /// <para></para>
    /// [EN] Configures automatic validation error collection.
    /// </summary>
    public ReturnConfigurationBuilder WithValidationErrorCollection(bool autoCollect = true)
    {
        _configuration.AutoCollectValidationErrors = autoCollect;
        return this;
    }
    
    /// <summary>
    /// [TR] JSON serileştirme ayarlarını yapılandırır.
    /// <para></para>
    /// [EN] Configures JSON serialization settings.
    /// </summary>
    public ReturnConfigurationBuilder WithJsonSettings(Action<JsonSettings> configure)
    {
        configure(_configuration.JsonSettings);
        return this;
    }
    
    /// <summary>
    /// [TR] Logger instance'ı ayarlar.
    /// <para></para>
    /// [EN] Sets the logger instance.
    /// </summary>
    public ReturnConfigurationBuilder WithLogger(ILogger logger)
    {
        _configuration.Logger = logger;
        return this;
    }
    
    /// <summary>
    /// [TR] Konfigürasyonu oluşturur.
    /// <para></para>
    /// [EN] Builds the configuration.
    /// </summary>
    public ReturnConfiguration Build()
    {
        return _configuration;
    }
}