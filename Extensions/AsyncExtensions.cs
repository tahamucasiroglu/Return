using System;
using System.Threading;
using System.Threading.Tasks;
using Return.Abstract;
using Return.Factory;
using System.Runtime.CompilerServices;

namespace Return.Extensions;

/// <summary>
/// [TR] Async işlemler için extension metodlar.
/// <para></para>
/// [EN] Extension methods for async operations.
/// </summary>
public static class AsyncExtensions
{
    /// <summary>
    /// [TR] Async işlem başarılıysa belirtilen async aksiyonu çalıştırır.
    /// <para></para>
    /// [EN] Executes the specified async action if successful.
    /// </summary>
    public static async Task<IReturn> OnSuccessAsync(this Task<IReturn> resultTask, Func<Task> action)
    {
        var result = await resultTask.ConfigureAwait(false);
        if (result.Status)
        {
            await action().ConfigureAwait(false);
        }
        return result;
    }
    
    /// <summary>
    /// [TR] Async işlem başarılıysa veri ile belirtilen async aksiyonu çalıştırır.
    /// <para></para>
    /// [EN] Executes the specified async action with data if successful.
    /// </summary>
    public static async Task<IReturn<T>> OnSuccessAsync<T>(this Task<IReturn<T>> resultTask, Func<T?, Task> action)
    {
        var result = await resultTask.ConfigureAwait(false);
        if (result.Status)
        {
            await action(result.Data).ConfigureAwait(false);
        }
        return result;
    }
    
    /// <summary>
    /// [TR] Async işlem başarısızsa belirtilen async aksiyonu çalıştırır.
    /// <para></para>
    /// [EN] Executes the specified async action if failed.
    /// </summary>
    public static async Task<IReturn> OnErrorAsync(this Task<IReturn> resultTask, Func<Task> action)
    {
        var result = await resultTask.ConfigureAwait(false);
        if (!result.Status)
        {
            await action().ConfigureAwait(false);
        }
        return result;
    }
    
    /// <summary>
    /// [TR] Async işlem başarısızsa hata bilgisi ile belirtilen async aksiyonu çalıştırır.
    /// <para></para>
    /// [EN] Executes the specified async action with error info if failed.
    /// </summary>
    public static async Task<IReturn> OnErrorAsync(this Task<IReturn> resultTask, Func<string?, Exception?, Task> action)
    {
        var result = await resultTask.ConfigureAwait(false);
        if (!result.Status)
        {
            await action(result.Message, result.Exception).ConfigureAwait(false);
        }
        return result;
    }
    
    /// <summary>
    /// [TR] Async veriyi dönüştürür.
    /// <para></para>
    /// [EN] Transforms async data.
    /// </summary>
    public static async Task<IReturn<TOut>> MapAsync<TIn, TOut>(this Task<IReturn<TIn>> resultTask, Func<TIn?, Task<TOut?>> mapper)
    {
        var result = await resultTask.ConfigureAwait(false);
        
        if (result.Status && result.Data != null)
        {
            try
            {
                var mappedData = await mapper(result.Data).ConfigureAwait(false);
                var successResult = ReturnFactory.Success(mappedData!)
                    .WithHttpStatusCode(result.HttpStatusCode ?? Enums.HttpStatusCode.OK);
                if (result.TraceId != null)
                    successResult = successResult.WithTraceId(result.TraceId);
                if (result.Source != null)
                    successResult = successResult.WithSource(result.Source);
                return successResult;
            }
            catch (Exception ex)
            {
                var exceptionResult = ReturnFactory.FromException<TOut>(ex);
                if (result.TraceId != null)
                    exceptionResult = exceptionResult.WithTraceId(result.TraceId);
                if (result.Source != null)
                    exceptionResult = exceptionResult.WithSource(result.Source);
                return exceptionResult;
            }
        }
        
        var errorResult = ReturnFactory.Error<TOut>(result.Message, result.Exception, result.ErrorCode)
            .WithHttpStatusCode(result.HttpStatusCode ?? Enums.HttpStatusCode.InternalServerError);
        if (result.TraceId != null)
            errorResult = errorResult.WithTraceId(result.TraceId);
        if (result.Source != null)
            errorResult = errorResult.WithSource(result.Source);
        return errorResult;
    }
    
    /// <summary>
    /// [TR] Async match işlemi yapar.
    /// <para></para>
    /// [EN] Performs async match operation.
    /// </summary>
    public static async Task<TResult> MatchAsync<T, TResult>(this Task<IReturn<T>> resultTask,
        Func<T?, Task<TResult>> onSuccess,
        Func<string?, Exception?, Task<TResult>> onError)
    {
        var result = await resultTask.ConfigureAwait(false);
        
        return result.Status
            ? await onSuccess(result.Data).ConfigureAwait(false)
            : await onError(result.Message, result.Exception).ConfigureAwait(false);
    }
    
    /// <summary>
    /// [TR] Try-catch bloğu ile async işlem yapar.
    /// <para></para>
    /// [EN] Executes async operation with try-catch block.
    /// </summary>
    public static async Task<IReturn> TryAsync(Func<Task> action, [CallerMemberName] string? source = null)
    {
        try
        {
            await action().ConfigureAwait(false);
            return ReturnFactory.Success().WithSource(source ?? "Unknown");
        }
        catch (Exception ex)
        {
            return ReturnFactory.FromException(ex).WithSource(source ?? "Unknown");
        }
    }
    
    /// <summary>
    /// [TR] Try-catch bloğu ile veri dönen async işlem yapar.
    /// <para></para>
    /// [EN] Executes async operation with try-catch block returning data.
    /// </summary>
    public static async Task<IReturn<T>> TryAsync<T>(Func<Task<T>> func, [CallerMemberName] string? source = null)
    {
        try
        {
            var result = await func().ConfigureAwait(false);
            return ReturnFactory.Success(result).WithSource(source ?? "Unknown");
        }
        catch (Exception ex)
        {
            return ReturnFactory.FromException<T>(ex).WithSource(source ?? "Unknown");
        }
    }
    
    /// <summary>
    /// [TR] Birden fazla async işlemi paralel çalıştırır.
    /// <para></para>
    /// [EN] Executes multiple async operations in parallel.
    /// </summary>
    public static async Task<IReturn[]> WhenAll(params Task<IReturn>[] tasks)
    {
        return await Task.WhenAll(tasks).ConfigureAwait(false);
    }
    
    /// <summary>
    /// [TR] Birden fazla async işlemi paralel çalıştırır (generic).
    /// <para></para>
    /// [EN] Executes multiple async operations in parallel (generic).
    /// </summary>
    public static async Task<IReturn<T>[]> WhenAll<T>(params Task<IReturn<T>>[] tasks)
    {
        return await Task.WhenAll(tasks).ConfigureAwait(false);
    }
    
    /// <summary>
    /// [TR] İlk tamamlanan async işlemin sonucunu döner.
    /// <para></para>
    /// [EN] Returns the result of the first completed async operation.
    /// </summary>
    public static async Task<IReturn> WhenAny(params Task<IReturn>[] tasks)
    {
        var completedTask = await Task.WhenAny(tasks).ConfigureAwait(false);
        return await completedTask.ConfigureAwait(false);
    }
    
    /// <summary>
    /// [TR] İlk tamamlanan async işlemin sonucunu döner (generic).
    /// <para></para>
    /// [EN] Returns the result of the first completed async operation (generic).
    /// </summary>
    public static async Task<IReturn<T>> WhenAny<T>(params Task<IReturn<T>>[] tasks)
    {
        var completedTask = await Task.WhenAny(tasks).ConfigureAwait(false);
        return await completedTask.ConfigureAwait(false);
    }
    
    /// <summary>
    /// [TR] Zaman aşımı ile async işlem yapar.
    /// <para></para>
    /// [EN] Executes async operation with timeout.
    /// </summary>
    public static async Task<IReturn<T>> WithTimeout<T>(this Task<IReturn<T>> task, TimeSpan timeout)
    {
        using var cts = new CancellationTokenSource(timeout);
        
        try
        {
            var completedTask = await Task.WhenAny(task, Task.Delay(Timeout.Infinite, cts.Token)).ConfigureAwait(false);
            
            if (completedTask == task)
            {
                cts.Cancel();
                return await task.ConfigureAwait(false);
            }
            
            return ReturnFactory.Timeout<T>($"Operation timed out after {timeout.TotalSeconds} seconds");
        }
        catch (OperationCanceledException)
        {
            return ReturnFactory.Timeout<T>($"Operation was cancelled after {timeout.TotalSeconds} seconds");
        }
    }
    
    /// <summary>
    /// [TR] Retry mekanizması ile async işlem yapar.
    /// <para></para>
    /// [EN] Executes async operation with retry mechanism.
    /// </summary>
    public static async Task<IReturn<T>> WithRetry<T>(Func<Task<IReturn<T>>> operation, int maxRetries = 3, TimeSpan? delay = null)
    {
        var actualDelay = delay ?? TimeSpan.FromSeconds(1);
        IReturn<T>? lastResult = null;
        
        for (int i = 0; i <= maxRetries; i++)
        {
            lastResult = await operation().ConfigureAwait(false);
            
            if (lastResult.Status)
                return lastResult;
            
            if (i < maxRetries)
                await Task.Delay(actualDelay).ConfigureAwait(false);
        }
        
        return lastResult ?? ReturnFactory.Error<T>("Retry operation failed");
    }
    
    /// <summary>
    /// [TR] IReturn'ü ValueTask'a dönüştürür.
    /// <para></para>
    /// [EN] Converts IReturn to ValueTask.
    /// </summary>
    public static ValueTask<IReturn<T>> ToValueTask<T>(this IReturn<T> result)
    {
        return new ValueTask<IReturn<T>>(result);
    }
    
    /// <summary>
    /// [TR] Task&lt;IReturn&gt;'ü ValueTask'a dönüştürür.
    /// <para></para>
    /// [EN] Converts Task&lt;IReturn&gt; to ValueTask.
    /// </summary>
    public static async ValueTask<IReturn<T>> ToValueTask<T>(this Task<IReturn<T>> task)
    {
        return await task.ConfigureAwait(false);
    }
}