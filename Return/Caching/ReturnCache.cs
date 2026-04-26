using Return.Concrete;

namespace Return.Caching;

/// <summary>
/// [TR] Sık kullanılan IReturn örnekleri için ön belleğe alınmış statik instance'lar.
/// Her çağrıda yeni nesne oluşturulmasını önleyerek GC baskısını azaltır.
/// <para></para>
/// [EN] Pre-cached static instances for commonly used IReturn objects.
/// Reduces GC pressure by avoiding new object creation on each call.
/// </summary>
public static class ReturnCache
{
	/// <summary>
	/// [TR] Parametresiz başarılı dönüş örneği. Her çağrıda aynı instance'ı döner.
	/// new SuccessReturn() yerine kullanılarak gereksiz heap allocation önlenir.
	/// <para></para>
	/// [EN] Parameterless success return instance. Returns the same instance on every call.
	/// Prevents unnecessary heap allocation when used instead of new SuccessReturn().
	/// </summary>
	public static SuccessReturn Success { get; } = new();

	/// <summary>
	/// [TR] Parametresiz hata dönüş örneği. Her çağrıda aynı instance'ı döner.
	/// new ErrorReturn() yerine kullanılarak gereksiz heap allocation önlenir.
	/// <para></para>
	/// [EN] Parameterless error return instance. Returns the same instance on every call.
	/// Prevents unnecessary heap allocation when used instead of new ErrorReturn().
	/// </summary>
	public static ErrorReturn Error { get; } = new();
}
