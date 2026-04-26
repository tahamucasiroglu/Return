using Return.Pure.Concrete;

namespace Return.Pure.Caching;

/// <summary>
/// [TR] Tekil cached SuccessReturn ve ErrorReturn instances.
/// <para></para>
/// [EN] Singleton cached SuccessReturn and ErrorReturn instances.
/// </summary>
public static class ReturnCache
{
	/// <summary>
	/// [TR] Cached başarılı sonuç.
	/// <para></para>
	/// [EN] Cached success result.
	/// </summary>
	public static readonly SuccessReturn Success = new();

	/// <summary>
	/// [TR] Cached hata sonucu.
	/// <para></para>
	/// [EN] Cached error result.
	/// </summary>
	public static readonly ErrorReturn Error = new();
}
