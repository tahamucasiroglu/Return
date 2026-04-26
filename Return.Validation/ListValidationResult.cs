using System.Collections.Generic;

namespace Return.Validation;

/// <summary>
/// [TR] Gecersiz ogeyi ve hata mesajlarini tutan kayit.
/// <para></para>
/// [EN] Record holding an invalid item and its error messages.
/// </summary>
public sealed record InvalidItem<T>(T Item, string Errors);

/// <summary>
/// [TR] Liste dogrulama sonucu. Gecerli ve gecersiz ogeleri ayirir.
/// <para></para>
/// [EN] List validation result. Separates valid and invalid items.
/// </summary>
public sealed record ListValidationResult<T>
{
	/// <summary>
	/// [TR] Dogrulamadan gecen ogeler.
	/// <para></para>
	/// [EN] Items that passed validation.
	/// </summary>
	public List<T> ValidItems { get; init; } = new();

	/// <summary>
	/// [TR] Dogrulamadan gecemeyen ogeler ve hata mesajlari.
	/// <para></para>
	/// [EN] Items that failed validation with error messages.
	/// </summary>
	public List<InvalidItem<T>> InvalidItems { get; init; } = new();

	/// <summary>
	/// [TR] Tum ogeler gecerli mi.
	/// <para></para>
	/// [EN] Whether all items are valid.
	/// </summary>
	public bool AllValid => InvalidItems.Count == 0;

	/// <summary>
	/// [TR] Gecerli oge sayisi.
	/// <para></para>
	/// [EN] Number of valid items.
	/// </summary>
	public int ValidCount => ValidItems.Count;

	/// <summary>
	/// [TR] Gecersiz oge sayisi.
	/// <para></para>
	/// [EN] Number of invalid items.
	/// </summary>
	public int InvalidCount => InvalidItems.Count;
}
