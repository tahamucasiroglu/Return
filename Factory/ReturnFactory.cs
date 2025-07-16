using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Return.Abstract;
using Return.Concrete;
using Return.Constants;
using Return.Enums;
using Return.Extensions;
using Return.Resources;
using Return.Services;

namespace Return.Factory;

/// <summary>
/// [TR] Return nesneleri oluşturmak için factory metodlar.
/// <para></para>
/// [EN] Factory methods for creating Return objects.
/// </summary>
public static class ReturnFactory
{
    /// <summary>
    /// [TR] Başarılı sonuç döner.
    /// <para></para>
    /// [EN] Returns successful result.
    /// </summary>
    public static IReturn Success(string? message = null)
    {
        return new SuccessReturn(message ?? ReturnService.GetMessage(Messages.Turkish.Success, Messages.English.Success))
        {
            HttpStatusCode = HttpStatusCode.OK
        };
    }
    
    /// <summary>
    /// [TR] Veri ile başarılı sonuç döner.
    /// <para></para>
    /// [EN] Returns successful result with data.
    /// </summary>
    public static IReturn<T> Success<T>(T data, string? message = null)
    {
        return new SuccessReturn<T>(data, message ?? ReturnService.GetMessage(Messages.Turkish.Success, Messages.English.Success))
        {
            HttpStatusCode = HttpStatusCode.OK
        };
    }
    
    /// <summary>
    /// [TR] Hata sonucu döner.
    /// <para></para>
    /// [EN] Returns error result.
    /// </summary>
    public static IReturn Error(string? message = null, Exception? exception = null, string? errorCode = null)
    {
        return new ErrorReturn(
            message ?? ReturnService.GetMessage(Messages.Turkish.Error, Messages.English.Error), 
            exception)
        {
            ErrorCode = errorCode ?? ErrorCodes.General.UnknownError,
            HttpStatusCode = HttpStatusCode.InternalServerError,
            ErrorCategory = ErrorCategory.Unknown
        };
    }
    
    /// <summary>
    /// [TR] Veri ile hata sonucu döner.
    /// <para></para>
    /// [EN] Returns error result with data.
    /// </summary>
    public static IReturn<T> Error<T>(string? message = null, Exception? exception = null, string? errorCode = null)
    {
        return new ErrorReturn<T>(
            default,
            message ?? ReturnService.GetMessage(Messages.Turkish.Error, Messages.English.Error), 
            exception)
        {
            ErrorCode = errorCode ?? ErrorCodes.General.UnknownError,
            HttpStatusCode = HttpStatusCode.InternalServerError,
            ErrorCategory = ErrorCategory.Unknown
        };
    }
    
    /// <summary>
    /// [TR] Doğrulama hatası döner.
    /// <para></para>
    /// [EN] Returns validation error.
    /// </summary>
    public static IReturn ValidationError(Dictionary<string, List<string>> errors, string? message = null)
    {
        return new ErrorReturn(
            message ?? ReturnService.GetMessage(Messages.Turkish.ValidationError, Messages.English.ValidationError))
        {
            ErrorCode = ErrorCodes.Validation.CustomValidation,
            HttpStatusCode = HttpStatusCode.UnprocessableEntity,
            ErrorCategory = ErrorCategory.Validation,
            ValidationErrors = errors
        };
    }
    
    /// <summary>
    /// [TR] Tek alan için doğrulama hatası döner.
    /// <para></para>
    /// [EN] Returns validation error for single field.
    /// </summary>
    public static IReturn ValidationError(string field, string error, string? message = null)
    {
        var errors = new Dictionary<string, List<string>>
        {
            [field] = new List<string> { error }
        };
        
        return ValidationError(errors, message);
    }
    
    /// <summary>
    /// [TR] Bulunamadı hatası döner.
    /// <para></para>
    /// [EN] Returns not found error.
    /// </summary>
    public static IReturn NotFound(string? message = null)
    {
        return new ErrorReturn(
            message ?? ReturnService.GetMessage(Messages.Turkish.RecordNotFound, Messages.English.RecordNotFound))
        {
            ErrorCode = ErrorCodes.Database.RecordNotFound,
            HttpStatusCode = HttpStatusCode.NotFound,
            ErrorCategory = ErrorCategory.NotFound
        };
    }
    
    /// <summary>
    /// [TR] Veri ile bulunamadı hatası döner.
    /// <para></para>
    /// [EN] Returns not found error with data.
    /// </summary>
    public static IReturn<T> NotFound<T>(string? message = null)
    {
        return new ErrorReturn<T>(
            default,
            message ?? ReturnService.GetMessage(Messages.Turkish.RecordNotFound, Messages.English.RecordNotFound))
        {
            ErrorCode = ErrorCodes.Database.RecordNotFound,
            HttpStatusCode = HttpStatusCode.NotFound,
            ErrorCategory = ErrorCategory.NotFound
        };
    }
    
    /// <summary>
    /// [TR] Yetkilendirme hatası döner.
    /// <para></para>
    /// [EN] Returns unauthorized error.
    /// </summary>
    public static IReturn Unauthorized(string? message = null)
    {
        return new ErrorReturn(
            message ?? ReturnService.GetMessage(Messages.Turkish.Unauthorized, Messages.English.Unauthorized))
        {
            ErrorCode = ErrorCodes.Authorization.Unauthorized,
            HttpStatusCode = HttpStatusCode.Unauthorized,
            ErrorCategory = ErrorCategory.Authentication
        };
    }
    
    /// <summary>
    /// [TR] Erişim reddedildi hatası döner.
    /// <para></para>
    /// [EN] Returns forbidden error.
    /// </summary>
    public static IReturn Forbidden(string? message = null)
    {
        return new ErrorReturn(
            message ?? ReturnService.GetMessage(Messages.Turkish.Forbidden, Messages.English.Forbidden))
        {
            ErrorCode = ErrorCodes.Authorization.Forbidden,
            HttpStatusCode = HttpStatusCode.Forbidden,
            ErrorCategory = ErrorCategory.Authorization
        };
    }
    
    /// <summary>
    /// [TR] Çakışma hatası döner.
    /// <para></para>
    /// [EN] Returns conflict error.
    /// </summary>
    public static IReturn Conflict(string? message = null)
    {
        return new ErrorReturn(message ?? ReturnService.GetMessage("Çakışma tespit edildi", "Conflict detected"))
        {
            ErrorCode = ErrorCodes.Database.DuplicateRecord,
            HttpStatusCode = HttpStatusCode.Conflict,
            ErrorCategory = ErrorCategory.Conflict
        };
    }
    
    /// <summary>
    /// [TR] Hatalı istek hatası döner.
    /// <para></para>
    /// [EN] Returns bad request error.
    /// </summary>
    public static IReturn BadRequest(string? message = null)
    {
        return new ErrorReturn(message ?? ReturnService.GetMessage("Hatalı istek", "Bad request"))
        {
            ErrorCode = ErrorCodes.General.InvalidOperation,
            HttpStatusCode = HttpStatusCode.BadRequest,
            ErrorCategory = ErrorCategory.Validation
        };
    }
    
    /// <summary>
    /// [TR] İşlem iptal edildi sonucu döner.
    /// <para></para>
    /// [EN] Returns operation cancelled result.
    /// </summary>
    public static IReturn Cancelled(string? message = null)
    {
        return new ErrorReturn(
            message ?? ReturnService.GetMessage(Messages.Turkish.OperationCancelled, Messages.English.OperationCancelled))
        {
            ErrorCode = ErrorCodes.General.OperationCancelled,
            HttpStatusCode = HttpStatusCode.BadRequest,
            ErrorCategory = ErrorCategory.Unknown
        };
    }
    
    /// <summary>
    /// [TR] Zaman aşımı hatası döner.
    /// <para></para>
    /// [EN] Returns timeout error.
    /// </summary>
    public static IReturn Timeout(string? message = null)
    {
        return new ErrorReturn(
            message ?? ReturnService.GetMessage(Messages.Turkish.Timeout, Messages.English.Timeout))
        {
            ErrorCode = ErrorCodes.Network.Timeout,
            HttpStatusCode = HttpStatusCode.GatewayTimeout,
            ErrorCategory = ErrorCategory.Timeout
        };
    }
    
    /// <summary>
    /// [TR] Veri ile zaman aşımı hatası döner.
    /// <para></para>
    /// [EN] Returns timeout error with data.
    /// </summary>
    public static IReturn<T> Timeout<T>(string? message = null)
    {
        return new ErrorReturn<T>(
            default,
            message ?? ReturnService.GetMessage(Messages.Turkish.Timeout, Messages.English.Timeout))
        {
            ErrorCode = ErrorCodes.Network.Timeout,
            HttpStatusCode = HttpStatusCode.GatewayTimeout,
            ErrorCategory = ErrorCategory.Timeout
        };
    }
    
    /// <summary>
    /// [TR] Servis kullanılamıyor hatası döner.
    /// <para></para>
    /// [EN] Returns service unavailable error.
    /// </summary>
    public static IReturn ServiceUnavailable(string? message = null)
    {
        return new ErrorReturn(
            message ?? ReturnService.GetMessage(Messages.Turkish.ServiceUnavailable, Messages.English.ServiceUnavailable))
        {
            ErrorCode = ErrorCodes.Network.ServiceUnavailable,
            HttpStatusCode = HttpStatusCode.ServiceUnavailable,
            ErrorCategory = ErrorCategory.Network
        };
    }
    
    /// <summary>
    /// [TR] Rate limit hatası döner.
    /// <para></para>
    /// [EN] Returns rate limit error.
    /// </summary>
    public static IReturn RateLimitExceeded(string? message = null)
    {
        return new ErrorReturn(
            message ?? ReturnService.GetMessage(Messages.Turkish.RateLimitExceeded, Messages.English.RateLimitExceeded))
        {
            ErrorCode = ErrorCodes.Network.RateLimitExceeded,
            HttpStatusCode = HttpStatusCode.TooManyRequests,
            ErrorCategory = ErrorCategory.RateLimit
        };
    }
    
    /// <summary>
    /// [TR] Oluşturuldu sonucu döner.
    /// <para></para>
    /// [EN] Returns created result.
    /// </summary>
    public static IReturn<T> Created<T>(T data, string? message = null)
    {
        return new SuccessReturn<T>(
            data,
            message ?? ReturnService.GetMessage("Kayıt oluşturuldu", "Record created"))
        {
            HttpStatusCode = HttpStatusCode.Created
        };
    }
    
    /// <summary>
    /// [TR] İçerik yok sonucu döner.
    /// <para></para>
    /// [EN] Returns no content result.
    /// </summary>
    public static IReturn NoContent(string? message = null)
    {
        return new SuccessReturn(
            message ?? ReturnService.GetMessage("İçerik yok", "No content"))
        {
            HttpStatusCode = HttpStatusCode.NoContent
        };
    }
    
    /// <summary>
    /// [TR] Exception'dan Return nesnesi oluşturur.
    /// <para></para>
    /// [EN] Creates Return object from exception.
    /// </summary>
    public static IReturn FromException(Exception exception, string? message = null)
    {
        var errorCategory = exception switch
        {
            ArgumentException => ErrorCategory.Validation,
            UnauthorizedAccessException => ErrorCategory.Authorization,
            FileNotFoundException => ErrorCategory.FileOperation,
            TimeoutException => ErrorCategory.Timeout,
            InvalidOperationException => ErrorCategory.Business,
            NotImplementedException => ErrorCategory.System,
            _ => ErrorCategory.Unknown
        };
        
        return new ErrorReturn(message ?? exception.Message, exception)
        {
            ErrorCode = ErrorCodes.General.SystemError,
            HttpStatusCode = HttpStatusCode.InternalServerError,
            ErrorCategory = errorCategory
        };
    }
    
    /// <summary>
    /// [TR] Exception'dan veri ile Return nesnesi oluşturur.
    /// <para></para>
    /// [EN] Creates Return object with data from exception.
    /// </summary>
    public static IReturn<T> FromException<T>(Exception exception, string? message = null)
    {
        var errorCategory = exception switch
        {
            ArgumentException => ErrorCategory.Validation,
            UnauthorizedAccessException => ErrorCategory.Authorization,
            FileNotFoundException => ErrorCategory.FileOperation,
            TimeoutException => ErrorCategory.Timeout,
            InvalidOperationException => ErrorCategory.Business,
            NotImplementedException => ErrorCategory.System,
            _ => ErrorCategory.Unknown
        };
        
        return new ErrorReturn<T>(default, message ?? exception.Message, exception)
        {
            ErrorCode = ErrorCodes.General.SystemError,
            HttpStatusCode = HttpStatusCode.InternalServerError,
            ErrorCategory = errorCategory
        };
    }
    
    /// <summary>
    /// [TR] Try-catch bloğu ile işlem yapar.
    /// <para></para>
    /// [EN] Executes operation with try-catch block.
    /// </summary>
    public static IReturn Try(Action action, [CallerMemberName] string? source = null)
    {
        try
        {
            action();
            return Success().WithSource(source ?? "Unknown");
        }
        catch (Exception ex)
        {
            return FromException(ex).WithSource(source ?? "Unknown");
        }
    }
    
    /// <summary>
    /// [TR] Try-catch bloğu ile veri dönen işlem yapar.
    /// <para></para>
    /// [EN] Executes operation with try-catch block returning data.
    /// </summary>
    public static IReturn<T> Try<T>(Func<T> func, [CallerMemberName] string? source = null)
    {
        try
        {
            var result = func();
            return Success(result).WithSource(source ?? "Unknown");
        }
        catch (Exception ex)
        {
            return FromException<T>(ex).WithSource(source ?? "Unknown");
        }
    }
}