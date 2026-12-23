using System;
using Return.Abstract;
using Return.Extensions;
using Return.Factory;
using Return.Map.Abstract;

namespace Return.Map.Extensions;

/// <summary>
/// [TR] IReturn üzerinde Map işlemini sağlayan genişleme metotları.
/// <para></para>
/// [EN] Extension methods providing Map operation on IReturn.
/// </summary>
public static class ReturnMappingExtensions
{
	private static readonly IReturnMapper _defaultMapper = new Mapping.ReturnMapper();
	private static IReturnMapper? _mapper;

	/// <summary>
	/// [TR] result.Map&lt;,&gt;() çağrılarının kullanacağı eşleyiciyi ayarlar. Süreç genelinde tektir; DI kullanmıyorsanız açılışta çağırın.
	/// <para></para>
	/// [EN] Sets the mapper used by result.Map&lt;,&gt;(). It is process-wide; call it at startup when you do not use DI.
	/// </summary>
	public static void Configure(IReturnMapper mapper)
	{
		_mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
	}

	internal static IReturnMapper GetMapper() => _mapper ?? _defaultMapper;

	/// <summary>
	/// [TR] Başarılı sonucun datasını TDestination tipine dönüştürür. Mesaj, uyarı düzeyi, hata kodu ve bağlam taşınır.
	/// Hatalı sonuçta dönüşüm yapılmaz, hata olduğu gibi geçer. Data null ise başarısız sonuç döner.
	/// Dönüşüm istisna fırlatırsa çağırana ulaşmaz: istisnayı Exception alanında taşıyan başarısız sonuç döner.
	/// <para></para>
	/// [EN] Maps successful result data to TDestination type. Message, warning severity, error code and context are carried over.
	/// A failed result is not mapped, its error passes through. Null data gives a failed result.
	/// An exception thrown by the conversion does not reach the caller: a failed result holding it in Exception is returned.
	/// </summary>
	public static IReturn<TDestination> Map<TSource, TDestination>(this IReturn<TSource> result) =>
		MapWith<TSource, TDestination>(result, GetMapper());

	/// <summary>
	/// [TR] Belirli bir mapper ile sonucun datasını TDestination tipine dönüştürür. Kurallar parametresiz Map ile aynıdır.
	/// <para></para>
	/// [EN] Maps result data to TDestination type using the specified mapper. Same rules as the parameterless Map.
	/// </summary>
	public static IReturn<TDestination> Map<TSource, TDestination>(
		this IReturn<TSource> result, IReturnMapper mapper) =>
		MapWith<TSource, TDestination>(result, mapper ?? throw new ArgumentNullException(nameof(mapper)));

	private static IReturn<TDestination> MapWith<TSource, TDestination>(IReturn<TSource> result, IReturnMapper mapper)
	{
		if (!result.Status)
			return ReturnExtensions.Map<TSource, TDestination>(result, static _ => default);

		if (result.Data is null)
		{
			// Başarı mesajı ("Kaydedildi") hata açıklaması olamaz; uyarının mesajı ise verinin neden boş olduğunu anlatır.
			var message = result.Severity == Severity.Warning ? result.Message : null;
			return Fail<TDestination>(result, message ?? "Source data is null.", result.Exception, result.ErrorCode);
		}

		TDestination mapped;
		try
		{
			mapped = mapper.Map<TSource, TDestination>(result.Data);
		}
		catch (Exception ex)
		{
			// Message istemciye gidebildiği için istisna metni oraya kopyalanmaz.
			return Fail<TDestination>(result, "Mapping failed.", ex, errorCode: null);
		}

		return ReturnExtensions.Map<TSource, TDestination>(result, _ => mapped);
	}

	// Builder bütün alanları kurucuya verir; sonradan atansalardı ReturnHooks sonucu bağlamı olmadan görürdü.
	private static IReturn<TDestination> Fail<TDestination>(IReturn source, string message, Exception? exception, int? errorCode)
	{
		var builder = Result.Create().WithError(message);

		if (exception is not null)
			builder.WithException(exception);
		if (errorCode is { } code)
			builder.WithErrorCode(code);

		if (source.Context is { } context)
		{
			if (context.TraceId is not null)
				builder.WithTraceId(context.TraceId);
			if (context.Timestamp is not null)
				builder.WithTimestamp(context.Timestamp);
			foreach (var pair in context.Metadata)
				builder.WithContext(pair.Key, pair.Value);
		}

		return builder.WithData<TDestination>(default).Build();
	}
}
