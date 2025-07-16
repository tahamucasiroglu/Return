using System;
using Microsoft.Extensions.Logging;
using Return.Abstract;
using Return.Configuration;
using Return.Services;
using System.Text;

namespace Return.Logging;

/// <summary>
/// [TR] Return için özel logger.
/// <para></para>
/// [EN] Custom logger for Return.
/// </summary>
public class ReturnLogger
{
    private readonly ILogger _logger;
    private readonly ReturnConfiguration _configuration;
    
    /// <summary>
    /// [TR] ReturnLogger constructor.
    /// <para></para>
    /// [EN] ReturnLogger constructor.
    /// </summary>
    public ReturnLogger(ILogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _configuration = ReturnService.Configuration;
    }
    
    /// <summary>
    /// [TR] IReturn sonucunu loglar.
    /// <para></para>
    /// [EN] Logs IReturn result.
    /// </summary>
    public void LogResult(IReturn result)
    {
        if (!_configuration.EnableLogging)
            return;
        
        if (result.Status && _configuration.LogSuccess)
        {
            LogSuccess(result);
        }
        else if (!result.Status && _configuration.LogErrors)
        {
            LogError(result);
        }
    }
    
    /// <summary>
    /// [TR] IReturn&lt;T&gt; sonucunu loglar.
    /// <para></para>
    /// [EN] Logs IReturn&lt;T&gt; result.
    /// </summary>
    public void LogResult<T>(IReturn<T> result)
    {
        if (!_configuration.EnableLogging)
            return;
        
        if (result.Status && _configuration.LogSuccess)
        {
            LogSuccess(result);
        }
        else if (!result.Status && _configuration.LogErrors)
        {
            LogError(result);
        }
    }
    
    private void LogSuccess(IReturn result)
    {
        var logLevel = _configuration.MinimumSuccessLogLevel switch
        {
            Enums.LogLevel.Debug => Microsoft.Extensions.Logging.LogLevel.Debug,
            Enums.LogLevel.Information => Microsoft.Extensions.Logging.LogLevel.Information,
            Enums.LogLevel.Warning => Microsoft.Extensions.Logging.LogLevel.Warning,
            _ => Microsoft.Extensions.Logging.LogLevel.Information
        };
        
        var logMessage = BuildLogMessage(result, true);
        _logger.Log(logLevel, logMessage);
    }
    
    private void LogError(IReturn result)
    {
        var logLevel = _configuration.ErrorLogLevel switch
        {
            Enums.LogLevel.Error => Microsoft.Extensions.Logging.LogLevel.Error,
            Enums.LogLevel.Critical => Microsoft.Extensions.Logging.LogLevel.Critical,
            Enums.LogLevel.Warning => Microsoft.Extensions.Logging.LogLevel.Warning,
            _ => Microsoft.Extensions.Logging.LogLevel.Error
        };
        
        var logMessage = BuildLogMessage(result, false);
        
        if (result.Exception != null && _configuration.IncludeExceptionDetails)
        {
            _logger.Log(logLevel, result.Exception, logMessage);
        }
        else
        {
            _logger.Log(logLevel, logMessage);
        }
    }
    
    private string BuildLogMessage(IReturn result, bool isSuccess)
    {
        var sb = new StringBuilder();
        
        sb.Append(isSuccess ? "[SUCCESS] " : "[ERROR] ");
        
        if (!string.IsNullOrEmpty(result.Message))
        {
            sb.Append($"Message: {result.Message}");
        }
        
        if (_configuration.IncludeSource && !string.IsNullOrEmpty(result.Source))
        {
            sb.Append($" | Source: {result.Source}");
        }
        
        if (!string.IsNullOrEmpty(result.ErrorCode))
        {
            sb.Append($" | ErrorCode: {result.ErrorCode}");
        }
        
        if (result.ErrorCategory != Enums.ErrorCategory.Unknown)
        {
            sb.Append($" | Category: {result.ErrorCategory}");
        }
        
        if (result.HttpStatusCode.HasValue)
        {
            sb.Append($" | HttpStatus: {(int)result.HttpStatusCode.Value}");
        }
        
        if (_configuration.IncludeTraceId && !string.IsNullOrEmpty(result.TraceId))
        {
            sb.Append($" | TraceId: {result.TraceId}");
        }
        
        if (_configuration.IncludeTimestamp)
        {
            sb.Append($" | Timestamp: {result.Timestamp:yyyy-MM-dd HH:mm:ss.fff}");
        }
        
        if (result.Duration.HasValue)
        {
            sb.Append($" | Duration: {result.Duration}ms");
        }
        
        if (result.ValidationErrors?.Count > 0)
        {
            sb.Append(" | ValidationErrors: ");
            foreach (var error in result.ValidationErrors)
            {
                sb.Append($"[{error.Key}: {string.Join(", ", error.Value)}] ");
            }
        }
        
        if (_configuration.IncludeExceptionDetails && result.Exception != null)
        {
            sb.Append($" | Exception: {result.Exception.GetType().Name} - {result.Exception.Message}");
            
            if (_configuration.IncludeStackTrace)
            {
                sb.AppendLine();
                sb.Append($"StackTrace: {result.Exception.StackTrace}");
            }
        }
        
        return sb.ToString();
    }
}