using System;
using System.Collections.Generic;
using System.Linq;

namespace Return.Map.Configuration;

/// <summary>
/// [TR] Mapper yapılandırma sınıfı. For metodu ile tip bazlı kurallar tanımlar.
/// Eşleme başlamadan yapılandırın: bir çift ilk kez eşlendikten sonra eklenen kural o çifte uygulanmaz.
/// <para></para>
/// [EN] Mapper configuration class. Defines type-based rules via For method.
/// Configure before mapping starts: a rule added after a pair was first mapped does not affect that pair.
/// </summary>
public sealed class MapperConfiguration
{
	internal Dictionary<(Type, Type), object> PropertyMappers { get; } = new();

	/// <summary>
	/// [TR] TSource - TDestination için kural ekler. Aynı çift için yeniden çağrılırsa yalnız
	/// yeni kural verilen property'ler değişir, diğer kurallar kalır.
	/// <para></para>
	/// [EN] Adds rules for TSource to TDestination mapping. When called again for the same pair, only
	/// the properties that get a new rule change; the other rules stay.
	/// </summary>
	public MapperConfiguration For<TSource, TDestination>(
		Action<PropertyMapper<TSource, TDestination>> configure)
	{
		var mapper = new PropertyMapper<TSource, TDestination>();
		configure(mapper);

		if (TryGetPropertyMapper<TSource, TDestination>(out var previous))
			mapper.Rules.AddRange(previous!.Rules.Where(old =>
				!mapper.Rules.Exists(rule => rule.DestinationPropertyName == old.DestinationPropertyName)).ToList());

		PropertyMappers[(typeof(TSource), typeof(TDestination))] = mapper;
		return this;
	}

	internal bool TryGetPropertyMapper<TSource, TDestination>(
		out PropertyMapper<TSource, TDestination>? mapper)
	{
		if (PropertyMappers.TryGetValue((typeof(TSource), typeof(TDestination)), out var raw))
		{
			mapper = (PropertyMapper<TSource, TDestination>)raw;
			return true;
		}
		mapper = null;
		return false;
	}
}
