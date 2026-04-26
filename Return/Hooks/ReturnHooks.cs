using System;
using Return.Abstract;

namespace Return.Hooks;

/// <summary>
/// [TR] Return nesneleri oluşturulduğunda bildirim sağlayan statik hook mekanizması.
/// Return.Logging paketi bu hook'u kullanarak otomatik loglama gerçekleştirir.
/// <para></para>
/// [EN] Static hook mechanism that notifies when Return objects are created.
/// The Return.Logging package uses this hook for automatic logging.
/// </summary>
public static class ReturnHooks
{
	private static Action<IReturn>? _onCreated;

	/// <summary>
	/// [TR] Bir Return nesnesi oluşturulduğunda çağrılacak delegate. Return.Logging paketi tarafından ayarlanır.
	/// <para></para>
	/// [EN] Delegate invoked when a Return object is created. Set by the Return.Logging package.
	/// </summary>
	public static Action<IReturn>? OnCreated
	{
		get => _onCreated;
		set => _onCreated = value;
	}

	/// <summary>
	/// [TR] Yeni oluşturulan Return nesnesini hook'a bildirir.
	/// <para></para>
	/// [EN] Notifies the hook about a newly created Return object.
	/// </summary>
	/// <param name="result">
	/// [TR] Oluşturulan Return nesnesi.
	/// <para></para>
	/// [EN] The created Return object.
	/// </param>
	public static void NotifyCreated(IReturn result)
	{
		_onCreated?.Invoke(result);
	}
}
