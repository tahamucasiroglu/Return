using System;
using Microsoft.Extensions.DependencyInjection;
using Return.Map.Abstract;
using Return.Map.Configuration;
using Return.Map.Extensions;
using Return.Map.Mapping;

namespace Return.Map.DependencyInjection;

/// <summary>
/// [TR] DI konteynerine Return mapper servisini ekleyen genişleme metotları.
/// result.Map&lt;,&gt;() süreç genelinde tek eşleyici kullanır: aynı süreçte iki host varsa son yapılandırılan geçerlidir.
/// <para></para>
/// [EN] Extension methods for registering Return mapper service into DI container.
/// result.Map&lt;,&gt;() uses one process-wide mapper: with two hosts in one process, the last one configured wins.
/// </summary>
public static class ReturnMappingServiceExtensions
{
	/// <summary>
	/// [TR] Kendi eşleyicinizi (Mapster adaptörü gibi) singleton olarak ekler. Kurucusundaki servisler DI'dan gelir.
	/// result.Map&lt;,&gt;() bu eşleyiciyi ancak <see cref="UseReturnMapper"/> çağrıldıktan sonra kullanır.
	/// <para></para>
	/// [EN] Registers your own mapper (a Mapster adapter for example) as a singleton. Its constructor arguments come from DI.
	/// result.Map&lt;,&gt;() uses this mapper only after <see cref="UseReturnMapper"/> has been called.
	/// </summary>
	public static IServiceCollection AddReturnMapper<TMapper>(
		this IServiceCollection services)
		where TMapper : class, IReturnMapper
	{
		return services.AddSingleton<IReturnMapper>(sp =>
		{
			var mapper = ActivatorUtilities.CreateInstance<TMapper>(sp);
			ReturnMappingExtensions.Configure(mapper);
			return mapper;
		});
	}

	/// <summary>
	/// [TR] Yerleşik ReturnMapper'ı verilen kurallarla ekler. Kurallar result.Map&lt;,&gt;() için hemen geçerlidir.
	/// <para></para>
	/// [EN] Registers built-in ReturnMapper with the given rules. The rules apply to result.Map&lt;,&gt;() immediately.
	/// </summary>
	public static IServiceCollection AddReturnMapper(
		this IServiceCollection services,
		Action<MapperConfiguration> configure)
	{
		var config = new MapperConfiguration();
		configure(config);

		var mapper = new ReturnMapper(config);
		ReturnMappingExtensions.Configure(mapper);
		return services.AddSingleton<IReturnMapper>(mapper);
	}

	/// <summary>
	/// [TR] Yerleşik ReturnMapper'ı varsayılan ayarlarla ekler.
	/// Daha önce ReturnMappingExtensions.Configure ile verilen eşleyiciye dokunmaz.
	/// <para></para>
	/// [EN] Registers built-in ReturnMapper with default settings.
	/// A mapper set earlier with ReturnMappingExtensions.Configure is left alone.
	/// </summary>
	public static IServiceCollection AddReturnMapper(this IServiceCollection services) =>
		services.AddSingleton<IReturnMapper>(_ => new ReturnMapper());

	/// <summary>
	/// [TR] DI'daki IReturnMapper'ı result.Map&lt;,&gt;() için etkinleştirir. Açılışta bir kez çağırın: app.Services.UseReturnMapper();
	/// <para></para>
	/// [EN] Activates the IReturnMapper from DI for result.Map&lt;,&gt;(). Call once at startup: app.Services.UseReturnMapper();
	/// </summary>
	public static void UseReturnMapper(this IServiceProvider provider) =>
		ReturnMappingExtensions.Configure(provider.GetRequiredService<IReturnMapper>());
}
