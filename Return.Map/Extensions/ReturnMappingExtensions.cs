using System;
using Return.Abstract;
using Return.Concrete;
using Return.Map.Abstract;

namespace Return.Map.Extensions;

/// <summary>
/// [TR] IReturn uzerinde Map islemini saglayan genisleme metotlari.
/// <para></para>
/// [EN] Extension methods providing Map operation on IReturn.
/// </summary>
public static class ReturnMappingExtensions
{
	private static readonly IReturnMapper _defaultMapper = new Mapping.ReturnMapper();
	private static IReturnMapper? _mapper;

	/// <summary>
	/// [TR] Global mapper provider ayarlar. DI kullanilmadiginda static olarak yapilandirilir.
	/// <para></para>
	/// [EN] Configures global mapper provider. Used for static configuration when DI is not available.
	/// </summary>
	public static void Configure(IReturnMapper mapper)
	{
		_mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
	}

	internal static IReturnMapper GetMapper() => _mapper ?? _defaultMapper;

	/// <summary>
	/// [TR] Basarili sonucun datasini TDestination tipine donusturur.
	/// Hatali sonuc veya null data durumunda mapping yapilmaz, hata korunur.
	/// <para></para>
	/// [EN] Maps successful result data to TDestination type.
	/// On error or null data, mapping is skipped and the error is preserved.
	/// </summary>
	public static IReturn<TDestination> Map<TSource, TDestination>(this IReturn<TSource> result)
	{
		if (!result.Status)
			return new ErrorReturn<TDestination>(result.Message, result.Exception);

		if (result.Data is null)
			return new ErrorReturn<TDestination>(default, result.Message ?? "Source data is null.");

		var mapper = GetMapper();
		var mapped = mapper.Map<TSource, TDestination>(result.Data);

		return new SuccessReturn<TDestination>(mapped, result.Message, result.Exception);
	}

	/// <summary>
	/// [TR] Belirli bir mapper ile sonucun datasini TDestination tipine donusturur.
	/// <para></para>
	/// [EN] Maps result data to TDestination type using the specified mapper.
	/// </summary>
	public static IReturn<TDestination> Map<TSource, TDestination>(
		this IReturn<TSource> result, IReturnMapper mapper)
	{
		if (mapper is null)
			throw new ArgumentNullException(nameof(mapper));

		if (!result.Status)
			return new ErrorReturn<TDestination>(result.Message, result.Exception);

		if (result.Data is null)
			return new ErrorReturn<TDestination>(default, result.Message ?? "Source data is null.");

		var mapped = mapper.Map<TSource, TDestination>(result.Data);

		return new SuccessReturn<TDestination>(mapped, result.Message, result.Exception);
	}
}
