using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Return.AspNetCore.Results;

namespace Return.AspNetCore.Extensions;

/// <summary>
/// [TR] Servis kaydı uzantıları. Program.cs'te kullanılır; ikisi de isteğe bağlıdır.
/// <para></para>
/// [EN] Service registration extensions. Used in Program.cs; both are optional.
/// </summary>
public static class ReturnServiceCollectionExtensions
{
	/// <summary>
	/// [TR] Seçenekleri uygulama genelinde kaydeder. ReturnResult ile seçenek verilmeden çağrılan
	/// UseReturnExceptionHandler ve UseReturnResponse bunları kullanır.
	/// <para></para>
	/// [EN] Registers the options for the whole application. They are used by ReturnResult and by
	/// UseReturnExceptionHandler and UseReturnResponse when those are called without their own options.
	/// </summary>
	public static IServiceCollection AddReturnAspNetCore(this IServiceCollection services, Action<ReturnAspNetCoreOptions>? configure = null)
	{
		var options = services.AddOptions<ReturnAspNetCoreOptions>();
		if (configure is not null)
			options.Configure(configure);
		return services;
	}

	/// <summary>
	/// [TR] Controller'dan doğrudan dönen IReturn nesnelerini ReturnResult gibi yazar: durum kodu sonuca göre
	/// belirlenir, gövde ToResponse biçimindedir. NotFound(result) gibi açıkça seçilen kod korunur.
	/// Yanıt her zaman JSON'dur, içerik pazarlığı yapılmaz.
	/// <para></para>
	/// [EN] Writes IReturn objects returned directly from controllers the way ReturnResult does: the status code
	/// follows the result and the body has the ToResponse shape. A code chosen explicitly, as in NotFound(result), is kept.
	/// The response is always JSON; there is no content negotiation.
	/// </summary>
	public static IMvcBuilder AddReturnResults(this IMvcBuilder builder)
	{
		builder.Services.Configure<MvcOptions>(options => options.Filters.Add(new ReturnResultFilter()));
		return builder;
	}
}
