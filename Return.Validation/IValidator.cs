using Return.Abstract;

namespace Return.Validation;

/// <summary>
/// [TR] T tipindeki nesneler icin dogrulama yapan interface.
/// Basarili ise Status=true olan IReturn doner,
/// basarisiz ise Status=false ile hata mesajlarini doner.
/// <para></para>
/// [EN] Interface for validating objects of type T.
/// Returns IReturn with Status=true if valid,
/// Status=false with error messages if invalid.
/// </summary>
public interface IValidator<T>
{
	/// <summary>
	/// [TR] Verilen nesneyi dogrular.
	/// <para></para>
	/// [EN] Validates the given object.
	/// </summary>
	IReturn<T> Validate(T data);
}
