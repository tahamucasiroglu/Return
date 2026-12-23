using System;
using System.Collections.Concurrent;
using Return.Map.Configuration;

namespace Return.Map.Mapping;

/// <summary>
/// [TR] Yerlesik yuksek performansli mapper. Expression tree derleyip cache'ler.
/// <para></para>
/// [EN] Built-in high-performance mapper. Compiles and caches expression trees.
/// </summary>
public sealed class ReturnMapper : Abstract.IReturnMapper
{
	private readonly MapperConfiguration? _configuration;
	private readonly ConcurrentDictionary<(Type, Type), Delegate> _localCache = new();
	private readonly bool _useLocalCache;

	/// <summary>
	/// [TR] Varsayilan constructor. Sadece convention-based mapping.
	/// <para></para>
	/// [EN] Default constructor. Convention-based mapping only.
	/// </summary>
	public ReturnMapper()
	{
		_configuration = null;
		_useLocalCache = false;
	}

	/// <summary>
	/// [TR] Yapilandirmali constructor. Ozel kurallarla mapping.
	/// <para></para>
	/// [EN] Configured constructor. Mapping with custom rules.
	/// </summary>
	public ReturnMapper(MapperConfiguration configuration)
	{
		_configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
		_useLocalCache = true;
	}

	/// <summary>
	/// [TR] Kaynak nesnesini TDestination tipine donusturur.
	/// <para></para>
	/// [EN] Maps source object to TDestination type.
	/// </summary>
	public TDestination Map<TSource, TDestination>(TSource source)
	{
		if (source is null)
			return default!;

		if (_useLocalCache)
		{
			var compiled = (Func<TSource, TDestination>)_localCache.GetOrAdd(
				(typeof(TSource), typeof(TDestination)),
				static (_, configuration) => ExpressionMapperBuilder.Build<TSource, TDestination>(configuration),
				_configuration);
			return compiled(source);
		}

		var globalCompiled = MapperCache.GetOrCompile(static () =>
			ExpressionMapperBuilder.Build<TSource, TDestination>());

		return globalCompiled(source);
	}
}
