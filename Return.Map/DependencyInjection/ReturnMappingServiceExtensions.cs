using System;
using Microsoft.Extensions.DependencyInjection;
using Return.Map.Abstract;
using Return.Map.Configuration;
using Return.Map.Extensions;
using Return.Map.Mapping;

namespace Return.Map.DependencyInjection;

/// <summary>
/// [TR] DI konteynerine Return mapper servisini ekleyen genisleme metotlari.
/// <para></para>
/// [EN] Extension methods for registering Return mapper service into DI container.
/// </summary>
public static class ReturnMappingServiceExtensions
{
	/// <summary>
	/// [TR] IReturnMapper servisini DI konteynerine singleton olarak ekler.
	/// <para></para>
	/// [EN] Registers IReturnMapper service as singleton in DI container.
	/// </summary>
	public static IServiceCollection AddReturnMapper<TMapper>(
		this IServiceCollection services)
		where TMapper : class, IReturnMapper
	{
		services.AddSingleton<IReturnMapper, TMapper>();
		services.AddSingleton(sp =>
		{
			var mapper = sp.GetRequiredService<IReturnMapper>();
			ReturnMappingExtensions.Configure(mapper);
			return mapper;
		});
		return services;
	}

	/// <summary>
	/// [TR] Yerlesik ReturnMapper servisini ozel yapilandirma ile DI konteynerine ekler.
	/// <para></para>
	/// [EN] Registers built-in ReturnMapper with custom configuration into DI container.
	/// </summary>
	public static IServiceCollection AddReturnMapper(
		this IServiceCollection services,
		Action<MapperConfiguration> configure)
	{
		var config = new MapperConfiguration();
		configure(config);

		services.AddSingleton<IReturnMapper>(new ReturnMapper(config));
		services.AddSingleton(sp =>
		{
			var mapper = sp.GetRequiredService<IReturnMapper>();
			ReturnMappingExtensions.Configure(mapper);
			return mapper;
		});
		return services;
	}

	/// <summary>
	/// [TR] Yerlesik ReturnMapper servisini varsayilan ayarlarla DI konteynerine ekler.
	/// <para></para>
	/// [EN] Registers built-in ReturnMapper with default settings into DI container.
	/// </summary>
	public static IServiceCollection AddReturnMapper(this IServiceCollection services)
	{
		services.AddSingleton<IReturnMapper, ReturnMapper>();
		services.AddSingleton(sp =>
		{
			var mapper = sp.GetRequiredService<IReturnMapper>();
			ReturnMappingExtensions.Configure(mapper);
			return mapper;
		});
		return services;
	}
}
