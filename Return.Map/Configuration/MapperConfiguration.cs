using System;
using System.Collections.Generic;

namespace Return.Map.Configuration;

/// <summary>
/// [TR] Mapper yapilandirma sinifi. For metodu ile tip bazli kurallar tanimlar.
/// <para></para>
/// [EN] Mapper configuration class. Defines type-based rules via For method.
/// </summary>
public sealed class MapperConfiguration
{
	internal Dictionary<(Type, Type), object> PropertyMappers { get; } = new();

	/// <summary>
	/// [TR] TSource - TDestination icin kural olusturucu ekler.
	/// <para></para>
	/// [EN] Adds rule builder for TSource to TDestination mapping.
	/// </summary>
	public MapperConfiguration For<TSource, TDestination>(
		Action<PropertyMapper<TSource, TDestination>> configure)
	{
		var mapper = new PropertyMapper<TSource, TDestination>();
		configure(mapper);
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
