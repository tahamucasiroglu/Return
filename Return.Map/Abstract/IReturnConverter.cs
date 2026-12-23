namespace Return.Map.Abstract;

/// <summary>
/// [TR] Tek bir tür çifti için kendi dönüşümünüz. MapperConfiguration.Use ile kaydedilir, sonra result.Map&lt;,&gt;() onu kullanır.
/// Bütün türleri bir kütüphaneye (ör. Mapster) bırakacaksanız bunun yerine <see cref="IReturnMapper"/> uygulayın.
/// <para></para>
/// [EN] Your own conversion for a single pair of types. Register it with MapperConfiguration.Use and result.Map&lt;,&gt;() will use it.
/// To hand every type over to a library (Mapster for example) implement <see cref="IReturnMapper"/> instead.
/// </summary>
public interface IReturnConverter<in TSource, out TDestination>
{
	/// <summary>
	/// [TR] Kaynağı hedef türe dönüştürür. Kaynak null ise çağrılmaz. Eşleyici singleton olduğu için aynı anda
	/// birden çok iş parçacığından çağrılabilir. Fırlatılan istisna result.Map&lt;,&gt;() içinde başarısız sonuca dönüşür.
	/// <para></para>
	/// [EN] Converts the source to the destination type. Not called for a null source. The mapper is a singleton, so this may be
	/// called from several threads at once. An exception thrown here becomes a failed result in result.Map&lt;,&gt;().
	/// </summary>
	TDestination Convert(TSource source);
}
