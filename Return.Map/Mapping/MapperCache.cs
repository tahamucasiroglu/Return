using System;
using System.Collections.Concurrent;

namespace Return.Map.Mapping;

/// <summary>
/// [TR] Derlenmis mapper delegate'lerini (Type,Type) anahtariyla cache'ler.
/// <para></para>
/// [EN] Caches compiled mapper delegates by (Type,Type) key.
/// </summary>
public static class MapperCache
{
	private static readonly ConcurrentDictionary<(Type, Type), Delegate> _cache = new();

	/// <summary>
	/// [TR] Cache'den getir veya expression derle.
	/// <para></para>
	/// [EN] Get from cache or compile expression.
	/// </summary>
	public static Func<TSource, TDestination> GetOrCompile<TSource, TDestination>(
		Func<Func<TSource, TDestination>> compileFactory)
	{
		return (Func<TSource, TDestination>)_cache.GetOrAdd(
			(typeof(TSource), typeof(TDestination)),
			static (_, factory) => factory(),
			compileFactory);
	}

	/// <summary>
	/// [TR] Cache'i temizler.
	/// <para></para>
	/// [EN] Clears the cache.
	/// </summary>
	public static void Clear() => _cache.Clear();
}
