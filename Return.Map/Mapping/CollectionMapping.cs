using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Return.Map.Mapping;

/// <summary>
/// [TR] Dizi ve liste eşlemesi: öğe eşleyicisini kaynağın her öğesine uygular.
/// <para></para>
/// [EN] Array and list mapping: applies the item mapper to every item of the source.
/// </summary>
internal static class CollectionMapping
{
	private static readonly HashSet<Type> _listTypes = new()
	{
		typeof(List<>), typeof(IList<>), typeof(ICollection<>), typeof(IEnumerable<>),
		typeof(IReadOnlyList<>), typeof(IReadOnlyCollection<>)
	};

	/// <summary>
	/// [TR] Func&lt;source, destination&gt; üretir. Türler koleksiyon çifti değilse ya da getItemMapper null dönerse null.
	/// <para></para>
	/// [EN] Creates a Func&lt;source, destination&gt;. Null when the types are not a collection pair or getItemMapper returns null.
	/// </summary>
	public static Delegate? TryBuild(Type source, Type destination, Func<Type, Type, Delegate?> getItemMapper)
	{
		if (GetDestinationItem(destination) is not { } destinationItem || GetSourceItem(source) is not { } sourceItem)
			return null;

		if (getItemMapper(sourceItem, destinationItem) is not { } itemMapper)
			return null;

		return (Delegate)typeof(CollectionMapping)
			.GetMethod(nameof(Create), BindingFlags.NonPublic | BindingFlags.Static)!
			.MakeGenericMethod(source, sourceItem, destination, destinationItem)
			.Invoke(null, new object[] { itemMapper })!;
	}

	/// <summary>
	/// [TR] Özellikleriyle eşlenirse öğeleri sessizce kaybolacak türler: sistem koleksiyonları ve yazılabilir indeksleyicili listeler.
	/// Yalnız IEnumerable uygulayan kullanıcı sınıfları (ör. Total taşıyan bir sayfa) bunların dışındadır.
	/// <para></para>
	/// [EN] Types that would silently lose their items when mapped by properties: system collections and lists with a writable indexer.
	/// User classes that merely implement IEnumerable (a page carrying Total, for example) are not included.
	/// </summary>
	public static bool IsUnsupported(Type destination) =>
		destination.IsArray
		|| destination.Namespace?.StartsWith("System.Collections", StringComparison.Ordinal) == true
		|| (typeof(System.Collections.IEnumerable).IsAssignableFrom(destination)
			&& destination.GetProperties().Any(p => p.CanWrite && p.GetIndexParameters().Length > 0));

	private static Type? GetDestinationItem(Type type)
	{
		if (type.IsArray)
			return type.GetArrayRank() == 1 ? type.GetElementType() : null;

		return type.IsGenericType && _listTypes.Contains(type.GetGenericTypeDefinition())
			? type.GenericTypeArguments[0]
			: null;
	}

	private static Type? GetSourceItem(Type type) =>
		type.GetInterfaces().Prepend(type)
			.FirstOrDefault(t => t.IsGenericType && t.GetGenericTypeDefinition() == typeof(IEnumerable<>))
			?.GenericTypeArguments[0];

	private static Func<TSource, TDestination> Create<TSource, TSourceItem, TDestination, TDestinationItem>(
		Func<TSourceItem, TDestinationItem> map)
		where TSource : IEnumerable<TSourceItem>
	{
		if (typeof(TDestination).IsArray)
			return source => (TDestination)(object)ToList(source, map).ToArray();

		return source => (TDestination)(object)ToList(source, map);
	}

	private static List<TDestinationItem> ToList<TSourceItem, TDestinationItem>(
		IEnumerable<TSourceItem> source, Func<TSourceItem, TDestinationItem> map)
	{
		var items = source.TryGetNonEnumeratedCount(out var count)
			? new List<TDestinationItem>(count)
			: new List<TDestinationItem>();

		foreach (var item in source)
			items.Add(item is null ? default! : map(item));

		return items;
	}
}
