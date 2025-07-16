using Return.Abstract;
using Return.Http;
using Return.Services;
using System.Text.Json;

namespace Return.Extensions;

/// <summary>
/// [TR] HTTP/API entegrasyonu için extension metodlar.
/// <para></para>
/// [EN] Extension methods for HTTP/API integration.
/// </summary>
public static class HttpExtensions
{
    /// <summary>
    /// [TR] IReturn'ü ApiResponse'a dönüştürür.
    /// <para></para>
    /// [EN] Converts IReturn to ApiResponse.
    /// </summary>
    public static ApiResponse ToApiResponse(this IReturn result)
    {
        return new ApiResponse
        {
            Success = result.Status,
            Message = result.Message,
            ErrorCode = result.ErrorCode,
            StatusCode = (int)(result.HttpStatusCode ?? (result.Status ? Enums.HttpStatusCode.OK : Enums.HttpStatusCode.InternalServerError)),
            Timestamp = result.Timestamp,
            TraceId = result.TraceId,
            Errors = result.ValidationErrors,
            Duration = result.Duration
        };
    }
    
    /// <summary>
    /// [TR] IReturn&lt;T&gt;'yi ApiResponse&lt;T&gt;'ye dönüştürür.
    /// <para></para>
    /// [EN] Converts IReturn&lt;T&gt; to ApiResponse&lt;T&gt;.
    /// </summary>
    public static ApiResponse<T> ToApiResponse<T>(this IReturn<T> result)
    {
        return new ApiResponse<T>
        {
            Success = result.Status,
            Message = result.Message,
            ErrorCode = result.ErrorCode,
            StatusCode = (int)(result.HttpStatusCode ?? (result.Status ? Enums.HttpStatusCode.OK : Enums.HttpStatusCode.InternalServerError)),
            Timestamp = result.Timestamp,
            TraceId = result.TraceId,
            Errors = result.ValidationErrors,
            Duration = result.Duration,
            Data = result.Data
        };
    }
    
    /// <summary>
    /// [TR] IReturn'ü JSON string'e serileştirir.
    /// <para></para>
    /// [EN] Serializes IReturn to JSON string.
    /// </summary>
    public static string ToJson(this IReturn result)
    {
        var config = ReturnService.Configuration;
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = config.JsonSettings.UseCamelCase ? JsonNamingPolicy.CamelCase : null,
            WriteIndented = config.JsonSettings.Indented,
            DefaultIgnoreCondition = config.JsonSettings.IncludeNullValues 
                ? System.Text.Json.Serialization.JsonIgnoreCondition.Never 
                : System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };
        
        if (config.JsonSettings.SerializeEnumsAsStrings)
        {
            options.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
        }
        
        return JsonSerializer.Serialize(result.ToApiResponse(), options);
    }
    
    /// <summary>
    /// [TR] IReturn&lt;T&gt;'yi JSON string'e serileştirir.
    /// <para></para>
    /// [EN] Serializes IReturn&lt;T&gt; to JSON string.
    /// </summary>
    public static string ToJson<T>(this IReturn<T> result)
    {
        var config = ReturnService.Configuration;
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = config.JsonSettings.UseCamelCase ? JsonNamingPolicy.CamelCase : null,
            WriteIndented = config.JsonSettings.Indented,
            DefaultIgnoreCondition = config.JsonSettings.IncludeNullValues 
                ? System.Text.Json.Serialization.JsonIgnoreCondition.Never 
                : System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };
        
        if (config.JsonSettings.SerializeEnumsAsStrings)
        {
            options.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
        }
        
        return JsonSerializer.Serialize(result.ToApiResponse(), options);
    }
    
    /// <summary>
    /// [TR] HTTP durum kodunu otomatik ayarlar.
    /// <para></para>
    /// [EN] Automatically sets HTTP status code.
    /// </summary>
    public static T AutoMapHttpStatusCode<T>(this T result) where T : IReturn
    {
        if (!ReturnService.Configuration.AutoMapHttpStatusCode || result.HttpStatusCode.HasValue)
            return result;
        
        var statusCode = result.ErrorCategory switch
        {
            Enums.ErrorCategory.Validation => Enums.HttpStatusCode.UnprocessableEntity,
            Enums.ErrorCategory.Authentication => Enums.HttpStatusCode.Unauthorized,
            Enums.ErrorCategory.Authorization => Enums.HttpStatusCode.Forbidden,
            Enums.ErrorCategory.NotFound => Enums.HttpStatusCode.NotFound,
            Enums.ErrorCategory.Conflict => Enums.HttpStatusCode.Conflict,
            Enums.ErrorCategory.RateLimit => Enums.HttpStatusCode.TooManyRequests,
            Enums.ErrorCategory.Timeout => Enums.HttpStatusCode.GatewayTimeout,
            Enums.ErrorCategory.Business => Enums.HttpStatusCode.BadRequest,
            _ => result.Status ? Enums.HttpStatusCode.OK : Enums.HttpStatusCode.InternalServerError
        };
        
        return result.WithHttpStatusCode(statusCode);
    }
}