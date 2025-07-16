using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Return.Configuration;
using Return.Logging;
using Return.Services;

namespace Return.Extensions;

/// <summary>
/// [TR] Dependency Injection için extension metodlar.
/// <para></para>
/// [EN] Extension methods for Dependency Injection.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// [TR] Return servislerini DI container'a ekler.
    /// <para></para>
    /// [EN] Adds Return services to DI container.
    /// </summary>
    public static IServiceCollection AddReturn(this IServiceCollection services)
    {
        return services.AddReturn(builder => { });
    }
    
    /// <summary>
    /// [TR] Return servislerini yapılandırma ile DI container'a ekler.
    /// <para></para>
    /// [EN] Adds Return services with configuration to DI container.
    /// </summary>
    public static IServiceCollection AddReturn(this IServiceCollection services, Action<ReturnConfigurationBuilder> configure)
    {
        var builder = new ReturnConfigurationBuilder();
        configure(builder);
        var configuration = builder.Build();
        
        // Konfigürasyonu global olarak ayarla
        ReturnService.Configure(configuration);
        
        // Konfigürasyonu DI'a ekle
        services.AddSingleton(configuration);
        
        // Logger varsa ekle
        if (configuration.EnableLogging)
        {
            services.AddTransient<ReturnLogger>(provider =>
            {
                var logger = provider.GetService<ILogger<ReturnLogger>>() 
                    ?? provider.GetRequiredService<ILoggerFactory>().CreateLogger<ReturnLogger>();
                    
                return new ReturnLogger(logger);
            });
        }
        
        return services;
    }
    
    /// <summary>
    /// [TR] Return servislerini Türkçe dil desteği ile ekler.
    /// <para></para>
    /// [EN] Adds Return services with Turkish language support.
    /// </summary>
    public static IServiceCollection AddReturnTurkish(this IServiceCollection services)
    {
        return services.AddReturn(builder => builder.WithDefaultLanguage(Enums.Language.Turkish));
    }
    
    /// <summary>
    /// [TR] Return servislerini İngilizce dil desteği ile ekler.
    /// <para></para>
    /// [EN] Adds Return services with English language support.
    /// </summary>
    public static IServiceCollection AddReturnEnglish(this IServiceCollection services)
    {
        return services.AddReturn(builder => builder.WithDefaultLanguage(Enums.Language.English));
    }
    
    /// <summary>
    /// [TR] Return servislerini özel logger ile ekler.
    /// <para></para>
    /// [EN] Adds Return services with custom logger.
    /// </summary>
    public static IServiceCollection AddReturn(this IServiceCollection services, ILogger logger)
    {
        return services.AddReturn(builder => builder.WithLogger(logger));
    }
    
    /// <summary>
    /// [TR] Return servislerini tam özellikli olarak ekler.
    /// <para></para>
    /// [EN] Adds Return services with full features.
    /// </summary>
    public static IServiceCollection AddReturnWithFullFeatures(this IServiceCollection services)
    {
        return services.AddReturn(builder => builder
            .WithDefaultLanguage(Enums.Language.English)
            .WithLogging(true)
            .WithErrorLogging(true, Enums.LogLevel.Error)
            .WithSuccessLogging(true, Enums.LogLevel.Information)
            .WithTimestamp(true)
            .WithTraceId(true)
            .WithSourceInfo(true)
            .WithExceptionDetails(true, false)
            .WithPerformanceTracking(true)
            .WithHttpStatusCodeMapping(true)
            .WithValidationErrorCollection(true)
            .WithJsonSettings(json =>
            {
                json.UseCamelCase = true;
                json.SerializeEnumsAsStrings = true;
                json.IncludeNullValues = false;
                json.Indented = false;
            }));
    }
    
    /// <summary>
    /// [TR] Return servislerini minimal özelliklerle ekler.
    /// <para></para>
    /// [EN] Adds Return services with minimal features.
    /// </summary>
    public static IServiceCollection AddReturnMinimal(this IServiceCollection services)
    {
        return services.AddReturn(builder => builder
            .WithLogging(false)
            .WithTimestamp(false)
            .WithTraceId(false)
            .WithSourceInfo(false)
            .WithPerformanceTracking(false));
    }
    
    /// <summary>
    /// [TR] Return servislerini API için optimize edilmiş şekilde ekler.
    /// <para></para>
    /// [EN] Adds Return services optimized for API.
    /// </summary>
    public static IServiceCollection AddReturnForApi(this IServiceCollection services)
    {
        return services.AddReturn(builder => builder
            .WithDefaultLanguage(Enums.Language.English)
            .WithLogging(true)
            .WithErrorLogging(true, Enums.LogLevel.Error)
            .WithSuccessLogging(false)
            .WithTimestamp(true)
            .WithTraceId(true)
            .WithSourceInfo(false)
            .WithExceptionDetails(false, false) // Güvenlik için production'da exception detayları kapalı
            .WithHttpStatusCodeMapping(true)
            .WithValidationErrorCollection(true)
            .WithJsonSettings(json =>
            {
                json.UseCamelCase = true;
                json.SerializeEnumsAsStrings = true;
                json.IncludeNullValues = false;
                json.Indented = false;
            }));
    }
}