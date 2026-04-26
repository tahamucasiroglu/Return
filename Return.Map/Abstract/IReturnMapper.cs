namespace Return.Map.Abstract;

/// <summary>
/// [TR] Mapper provider interface. AutoMapper, Mapster ve yerlesik mapper bu interface'i uygular.
/// <para></para>
/// [EN] Mapper provider interface. AutoMapper, Mapster and built-in mapper implement this.
/// </summary>
public interface IReturnMapper
{
	/// <summary>
	/// [TR] Source nesnesini TDestination tipine donusturur.
	/// <para></para>
	/// [EN] Maps source object to TDestination type.
	/// </summary>
	TDestination Map<TSource, TDestination>(TSource source);
}
