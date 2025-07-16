using System;
using System.Collections.Generic;
using Return.Abstract;
using Return.Base;
using Return.Concrete;
using Return.Enums;
using Return.Services;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Return.Extensions;

/// <summary>
/// [TR] Return tipi için extension metodlar.
/// <para></para>
/// [EN] Extension methods for Return types.
/// </summary>
public static class ReturnExtensions
{
    /// <summary>
    /// [TR] Başarılı ise belirtilen aksiyonu çalıştırır.
    /// <para></para>
    /// [EN] Executes the specified action if successful.
    /// </summary>
    public static IReturn OnSuccess(this IReturn result, Action action)
    {
        if (result.Status)
        {
            action();
        }
        return result;
    }
    
    /// <summary>
    /// [TR] Başarılı ise belirtilen aksiyonu çalıştırır ve veriyi geçirir.
    /// <para></para>
    /// [EN] Executes the specified action with data if successful.
    /// </summary>
    public static IReturn<T> OnSuccess<T>(this IReturn<T> result, Action<T?> action)
    {
        if (result.Status)
        {
            action(result.Data);
        }
        return result;
    }
    
    /// <summary>
    /// [TR] Başarısız ise belirtilen aksiyonu çalıştırır.
    /// <para></para>
    /// [EN] Executes the specified action if failed.
    /// </summary>
    public static IReturn OnError(this IReturn result, Action action)
    {
        if (!result.Status)
        {
            action();
        }
        return result;
    }
    
    /// <summary>
    /// [TR] Başarısız ise belirtilen aksiyonu çalıştırır.
    /// <para></para>
    /// [EN] Executes the specified action if failed.
    /// </summary>
    public static IReturn<T> OnError<T>(this IReturn<T> result, Action action)
    {
        if (!result.Status)
        {
            action();
        }
        return result;
    }
    
    /// <summary>
    /// [TR] Başarısız ise belirtilen aksiyonu hata bilgisi ile çalıştırır.
    /// <para></para>
    /// [EN] Executes the specified action with error info if failed.
    /// </summary>
    public static IReturn OnError(this IReturn result, Action<string?, Exception?> action)
    {
        if (!result.Status)
        {
            action(result.Message, result.Exception);
        }
        return result;
    }
    
    /// <summary>
    /// [TR] Veriyi dönüştürür.
    /// <para></para>
    /// [EN] Transforms the data.
    /// </summary>
    public static IReturn<TOut> Map<TIn, TOut>(this IReturn<TIn> result, Func<TIn?, TOut?> mapper)
    {
        if (result.Status && result.Data != null)
        {
            var mappedData = mapper(result.Data);
            return new SuccessReturn<TOut>(mappedData, result.Message, result.Exception)
            {
                HttpStatusCode = result.HttpStatusCode,
                ErrorCode = result.ErrorCode,
                ErrorCategory = result.ErrorCategory,
                ValidationErrors = result.ValidationErrors,
                TraceId = result.TraceId,
                Source = result.Source,
                Duration = result.Duration,
                Metadata = result.Metadata
            };
        }
        
        return new ErrorReturn<TOut>(default, result.Message, result.Exception)
        {
            HttpStatusCode = result.HttpStatusCode,
            ErrorCode = result.ErrorCode,
            ErrorCategory = result.ErrorCategory,
            ValidationErrors = result.ValidationErrors,
            TraceId = result.TraceId,
            Source = result.Source,
            Duration = result.Duration,
            Metadata = result.Metadata
        };
    }
    
    /// <summary>
    /// [TR] Başarı/başarısızlık durumuna göre farklı işlemler yapar.
    /// <para></para>
    /// [EN] Performs different operations based on success/failure status.
    /// </summary>
    public static TResult Match<T, TResult>(this IReturn<T> result,
        Func<T?, TResult> onSuccess,
        Func<string?, Exception?, TResult> onError)
    {
        return result.Status
            ? onSuccess(result.Data)
            : onError(result.Message, result.Exception);
    }
    
    /// <summary>
    /// [TR] Başarı/başarısızlık durumuna göre farklı işlemler yapar.
    /// <para></para>
    /// [EN] Performs different operations based on success/failure status.
    /// </summary>
    public static TResult Match<TResult>(this IReturn result,
        Func<TResult> onSuccess,
        Func<string?, Exception?, TResult> onError)
    {
        return result.Status
            ? onSuccess()
            : onError(result.Message, result.Exception);
    }
    
    /// <summary>
    /// [TR] İz kimliği ekler.
    /// <para></para>
    /// [EN] Adds trace ID.
    /// </summary>
    public static T WithTraceId<T>(this T result, string traceId) where T : IReturn
    {
        return result switch
        {
            Return.Base.Return returnBase => (T)(object)(returnBase with { TraceId = traceId }),
            _ => result
        };
    }
    
    /// <summary>
    /// [TR] Kaynak bilgisi ekler.
    /// <para></para>
    /// [EN] Adds source information.
    /// </summary>
    public static T WithSource<T>(this T result, string source) where T : IReturn
    {
        return result switch
        {
            Return.Base.Return returnBase => (T)(object)(returnBase with { Source = source }),
            _ => result
        };
    }
    
    /// <summary>
    /// [TR] HTTP durum kodu ekler.
    /// <para></para>
    /// [EN] Adds HTTP status code.
    /// </summary>
    public static T WithHttpStatusCode<T>(this T result, HttpStatusCode statusCode) where T : IReturn
    {
        return result switch
        {
            Return.Base.Return returnBase => (T)(object)(returnBase with { HttpStatusCode = statusCode }),
            _ => result
        };
    }
    
    /// <summary>
    /// [TR] Hata kodu ekler.
    /// <para></para>
    /// [EN] Adds error code.
    /// </summary>
    public static T WithErrorCode<T>(this T result, string errorCode) where T : IReturn
    {
        return result switch
        {
            Return.Base.Return returnBase => (T)(object)(returnBase with { ErrorCode = errorCode }),
            _ => result
        };
    }
    
    /// <summary>
    /// [TR] Metadata ekler.
    /// <para></para>
    /// [EN] Adds metadata.
    /// </summary>
    public static T WithMetadata<T>(this T result, string key, object value) where T : IReturn
    {
        if (result is Return.Base.Return returnBase)
        {
            var metadata = returnBase.Metadata ?? new Dictionary<string, object>();
            metadata[key] = value;
            return (T)(object)(returnBase with { Metadata = metadata });
        }
        return result;
    }
    
    /// <summary>
    /// [TR] Doğrulama hatası ekler.
    /// <para></para>
    /// [EN] Adds validation error.
    /// </summary>
    public static T AddValidationError<T>(this T result, string field, string error) where T : IReturn
    {
        if (result is Return.Base.Return returnBase)
        {
            var validationErrors = returnBase.ValidationErrors ?? new Dictionary<string, List<string>>();
            
            if (!validationErrors.ContainsKey(field))
            {
                validationErrors[field] = new List<string>();
            }
            
            validationErrors[field].Add(error);
            
            return (T)(object)(returnBase with { ValidationErrors = validationErrors });
        }
        return result;
    }
    
    /// <summary>
    /// [TR] Logger'a loglar.
    /// <para></para>
    /// [EN] Logs to logger.
    /// </summary>
    public static T Log<T>(this T result, ILogger? logger = null) where T : IReturn
    {
        var config = ReturnService.Configuration;
        var targetLogger = logger ?? config.Logger;
        
        if (targetLogger == null || !config.EnableLogging)
            return result;
        
        if (result.Status && config.LogSuccess)
        {
            var successLevel = config.MinimumSuccessLogLevel switch
            {
                Enums.LogLevel.Debug => Microsoft.Extensions.Logging.LogLevel.Debug,
                Enums.LogLevel.Information => Microsoft.Extensions.Logging.LogLevel.Information,
                Enums.LogLevel.Warning => Microsoft.Extensions.Logging.LogLevel.Warning,
                _ => Microsoft.Extensions.Logging.LogLevel.Information
            };
            
            targetLogger.Log(successLevel, "Operation succeeded: {Message}", result.Message ?? "Success");
        }
        else if (!result.Status && config.LogErrors)
        {
            var errorLevel = config.ErrorLogLevel switch
            {
                Enums.LogLevel.Error => Microsoft.Extensions.Logging.LogLevel.Error,
                Enums.LogLevel.Critical => Microsoft.Extensions.Logging.LogLevel.Critical,
                Enums.LogLevel.Warning => Microsoft.Extensions.Logging.LogLevel.Warning,
                _ => Microsoft.Extensions.Logging.LogLevel.Error
            };
            
            if (result.Exception != null && config.IncludeExceptionDetails)
            {
                targetLogger.Log(errorLevel, result.Exception, "Operation failed: {Message} [Code: {ErrorCode}]", 
                    result.Message ?? "Error", 
                    result.ErrorCode ?? "Unknown");
            }
            else
            {
                targetLogger.Log(errorLevel, "Operation failed: {Message} [Code: {ErrorCode}]", 
                    result.Message ?? "Error", 
                    result.ErrorCode ?? "Unknown");
            }
        }
        
        return result;
    }
    
    /// <summary>
    /// [TR] Performans ölçümü başlatır.
    /// <para></para>
    /// [EN] Starts performance measurement.
    /// </summary>
    public static T StartPerformanceTracking<T>(this T result) where T : IReturn
    {
        if (ReturnService.Configuration.EnablePerformanceTracking)
        {
            return result.WithMetadata("_sw", Stopwatch.StartNew());
        }
        return result;
    }
    
    /// <summary>
    /// [TR] Performans ölçümünü bitirir.
    /// <para></para>
    /// [EN] Stops performance measurement.
    /// </summary>
    public static T StopPerformanceTracking<T>(this T result) where T : IReturn
    {
        if (ReturnService.Configuration.EnablePerformanceTracking && 
            result.Metadata?.TryGetValue("_sw", out var swObj) == true && 
            swObj is Stopwatch sw)
        {
            sw.Stop();
            if (result is Return.Base.Return returnBase)
            {
                return (T)(object)(returnBase with { Duration = sw.ElapsedMilliseconds });
            }
        }
        return result;
    }
}