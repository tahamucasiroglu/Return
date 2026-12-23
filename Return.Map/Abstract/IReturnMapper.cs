namespace Return.Map.Abstract;

/// <summary>
/// [TR] Bütün tür çiftlerini dönüştüren eşleyici. Yerleşik ReturnMapper bunu uygular; Mapster gibi bir kütüphane de
/// birkaç satırlık bir adaptörle bu arayüzden takılır. Tek bir çift için <see cref="IReturnConverter{TSource,TDestination}"/> yeter.
/// <para></para>
/// [EN] A mapper that converts every pair of types. The built-in ReturnMapper implements it; a library such as Mapster can be
/// plugged in through this interface with an adapter of a few lines. For a single pair <see cref="IReturnConverter{TSource,TDestination}"/> is enough.
/// </summary>
public interface IReturnMapper
{
	/// <summary>
	/// [TR] Kaynak nesneyi TDestination tipine dönüştürür.
	/// <para></para>
	/// [EN] Maps source object to TDestination type.
	/// </summary>
	TDestination Map<TSource, TDestination>(TSource source);
}
