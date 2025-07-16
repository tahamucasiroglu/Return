using Return.Abstract;
using Return.Concrete;
using Return.Factory;
using System.Collections.Generic;
using System.Linq;

namespace Return.Aggregation;

/// <summary>
/// [TR] Birden fazla Return sonucunu birleştirmek için yardımcı sınıf.
/// <para></para>
/// [EN] Helper class for aggregating multiple Return results.
/// </summary>
public static class ReturnAggregator
{
    /// <summary>
    /// [TR] Tüm sonuçlar başarılıysa başarılı döner.
    /// <para></para>
    /// [EN] Returns success if all results are successful.
    /// </summary>
    public static IReturn All(params IReturn[] results)
    {
        return All(results.AsEnumerable());
    }
    
    /// <summary>
    /// [TR] Tüm sonuçlar başarılıysa başarılı döner.
    /// <para></para>
    /// [EN] Returns success if all results are successful.
    /// </summary>
    public static IReturn All(IEnumerable<IReturn> results)
    {
        var resultList = results.ToList();
        
        if (!resultList.Any())
            return ReturnFactory.Success();
        
        var failedResults = resultList.Where(r => !r.Status).ToList();
        
        if (!failedResults.Any())
            return ReturnFactory.Success();
        
        var aggregatedErrors = new Dictionary<string, List<string>>();
        var errorMessages = new List<string>();
        
        foreach (var failed in failedResults)
        {
            if (!string.IsNullOrEmpty(failed.Message))
                errorMessages.Add(failed.Message);
            
            if (failed.ValidationErrors != null)
            {
                foreach (var error in failed.ValidationErrors)
                {
                    if (!aggregatedErrors.ContainsKey(error.Key))
                        aggregatedErrors[error.Key] = new List<string>();
                    
                    aggregatedErrors[error.Key].AddRange(error.Value);
                }
            }
        }
        
        var message = errorMessages.Any() 
            ? string.Join("; ", errorMessages) 
            : "One or more operations failed";
        
        var firstError = failedResults.First();
        
        return new ErrorReturn(message, firstError.Exception)
        {
            ErrorCode = firstError.ErrorCode,
            HttpStatusCode = firstError.HttpStatusCode,
            ErrorCategory = firstError.ErrorCategory,
            ValidationErrors = aggregatedErrors.Any() ? aggregatedErrors : null
        };
    }
    
    /// <summary>
    /// [TR] En az bir sonuç başarılıysa başarılı döner.
    /// <para></para>
    /// [EN] Returns success if at least one result is successful.
    /// </summary>
    public static IReturn Any(params IReturn[] results)
    {
        return Any(results.AsEnumerable());
    }
    
    /// <summary>
    /// [TR] En az bir sonuç başarılıysa başarılı döner.
    /// <para></para>
    /// [EN] Returns success if at least one result is successful.
    /// </summary>
    public static IReturn Any(IEnumerable<IReturn> results)
    {
        var resultList = results.ToList();
        
        if (!resultList.Any())
            return ReturnFactory.Error("No results to check");
        
        var successResult = resultList.FirstOrDefault(r => r.Status);
        
        if (successResult != null)
            return ReturnFactory.Success(successResult.Message);
        
        return All(results); // Hepsi başarısızsa, tüm hataları topla
    }
    
    /// <summary>
    /// [TR] Belirtilen sayıda başarılı sonuç varsa başarılı döner.
    /// <para></para>
    /// [EN] Returns success if specified count of results are successful.
    /// </summary>
    public static IReturn AtLeast(int count, params IReturn[] results)
    {
        return AtLeast(count, results.AsEnumerable());
    }
    
    /// <summary>
    /// [TR] Belirtilen sayıda başarılı sonuç varsa başarılı döner.
    /// <para></para>
    /// [EN] Returns success if specified count of results are successful.
    /// </summary>
    public static IReturn AtLeast(int count, IEnumerable<IReturn> results)
    {
        var resultList = results.ToList();
        var successCount = resultList.Count(r => r.Status);
        
        if (successCount >= count)
            return ReturnFactory.Success($"{successCount} operations succeeded");
        
        return ReturnFactory.Error($"Only {successCount} operations succeeded, but at least {count} were required");
    }
    
    /// <summary>
    /// [TR] Sonuçları başarılı ve başarısız olarak gruplar.
    /// <para></para>
    /// [EN] Groups results by success and failure.
    /// </summary>
    public static (IEnumerable<IReturn> Successes, IEnumerable<IReturn> Failures) Partition(IEnumerable<IReturn> results)
    {
        var resultList = results.ToList();
        return (
            resultList.Where(r => r.Status),
            resultList.Where(r => !r.Status)
        );
    }
    
    /// <summary>
    /// [TR] Sonuçları başarılı ve başarısız olarak gruplar (generic).
    /// <para></para>
    /// [EN] Groups results by success and failure (generic).
    /// </summary>
    public static (IEnumerable<IReturn<T>> Successes, IEnumerable<IReturn<T>> Failures) Partition<T>(IEnumerable<IReturn<T>> results)
    {
        var resultList = results.ToList();
        return (
            resultList.Where(r => r.Status),
            resultList.Where(r => !r.Status)
        );
    }
    
    /// <summary>
    /// [TR] Başarılı sonuçların verilerini toplar.
    /// <para></para>
    /// [EN] Collects data from successful results.
    /// </summary>
    public static IReturn<List<T>> CollectData<T>(IEnumerable<IReturn<T>> results)
    {
        var resultList = results.ToList();
        var successResults = resultList.Where(r => r.Status && r.Data != null).ToList();
        
        if (!successResults.Any())
        {
            var firstError = resultList.FirstOrDefault(r => !r.Status);
            if (firstError != null)
            {
                return new ErrorReturn<List<T>>(null, firstError.Message, firstError.Exception)
                {
                    ErrorCode = firstError.ErrorCode,
                    HttpStatusCode = firstError.HttpStatusCode,
                    ErrorCategory = firstError.ErrorCategory
                };
            }
            
            return ReturnFactory.Error<List<T>>("No successful results with data");
        }
        
        var data = successResults
            .Where(r => r.Data != null)
            .Select(r => r.Data!)
            .ToList();
        
        return ReturnFactory.Success(data);
    }
    
    /// <summary>
    /// [TR] İlk başarılı sonucu döner.
    /// <para></para>
    /// [EN] Returns the first successful result.
    /// </summary>
    public static IReturn<T> FirstSuccess<T>(IEnumerable<IReturn<T>> results)
    {
        var resultList = results.ToList();
        var success = resultList.FirstOrDefault(r => r.Status);
        
        if (success != null)
            return success;
        
        var firstError = resultList.FirstOrDefault();
        return firstError ?? ReturnFactory.Error<T>("No results provided");
    }
    
    /// <summary>
    /// [TR] Sonuçları birleştirip tek bir mesaj oluşturur.
    /// <para></para>
    /// [EN] Merges results into a single message.
    /// </summary>
    public static IReturn Merge(IEnumerable<IReturn> results, string separator = "; ")
    {
        var resultList = results.ToList();
        
        if (!resultList.Any())
            return ReturnFactory.Success();
        
        var allSuccess = resultList.All(r => r.Status);
        var messages = resultList
            .Where(r => !string.IsNullOrEmpty(r.Message))
            .Select(r => r.Message)
            .ToList();
        
        var mergedMessage = messages.Any() ? string.Join(separator, messages) : null;
        
        if (allSuccess)
            return ReturnFactory.Success(mergedMessage);
        
        var firstError = resultList.First(r => !r.Status);
        return new ErrorReturn(mergedMessage, firstError.Exception)
        {
            ErrorCode = firstError.ErrorCode,
            HttpStatusCode = firstError.HttpStatusCode,
            ErrorCategory = firstError.ErrorCategory
        };
    }
}