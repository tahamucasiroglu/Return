using System;
using System.Collections.Generic;
using System.Linq;
using Return.Map.Abstract;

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
	private readonly Dictionary<(Type, Type), Delegate> _converters = new();

	internal Dictionary<(Type, Type), object> PropertyMappers { get; } = new();

	internal bool IsStrict { get; private set; }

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

	/// <summary>
	/// [TR] TSource - TDestination dönüşümünü siz yaparsınız; For kurallarına ve yerleşik eşlemeye üstündür.
	/// Kendi operatörünüz için: Use&lt;User, UserDto&gt;(u => (UserDto)u). Liste öğelerinde ve türü uyuşmayan
	/// property'lerde de kullanılır. Null kaynak için çağrılmaz.
	/// <para></para>
	/// [EN] You do the TSource to TDestination conversion; it wins over For rules and the built-in mapping.
	/// For your own operator: Use&lt;User, UserDto&gt;(u => (UserDto)u). Also used for list items and for properties
	/// whose types differ. Not called for a null source.
	/// </summary>
	public MapperConfiguration Use<TSource, TDestination>(Func<TSource, TDestination> converter)
	{
		_converters[(typeof(TSource), typeof(TDestination))] = converter ?? throw new ArgumentNullException(nameof(converter));
		return this;
	}

	/// <summary>
	/// [TR] <see cref="IReturnConverter{TSource,TDestination}"/> uygulayan sınıfınızı kaydeder.
	/// <para></para>
	/// [EN] Registers your class implementing <see cref="IReturnConverter{TSource,TDestination}"/>.
	/// </summary>
	public MapperConfiguration Use<TSource, TDestination>(IReturnConverter<TSource, TDestination> converter)
	{
		if (converter is null)
			throw new ArgumentNullException(nameof(converter));

		return Use<TSource, TDestination>(converter.Convert);
	}

	/// <summary>
	/// [TR] Kaynakta karşılığı olmayan ya da türü uyuşmayan, kuralı da yazılmamış hedef üye varsa eşleme
	/// bunları listeleyen bir InvalidOperationException verir. Kapalıyken böyle üyeler başlangıç değerinde kalır.
	/// <para></para>
	/// [EN] When a destination member has no counterpart in the source, or an incompatible one, and no rule either, mapping throws
	/// an InvalidOperationException listing them. When off, such members keep their initial value.
	/// </summary>
	public MapperConfiguration Strict()
	{
		IsStrict = true;
		return this;
	}

	internal Delegate? GetConverter(Type source, Type destination) =>
		_converters.TryGetValue((source, destination), out var converter) ? converter : null;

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
