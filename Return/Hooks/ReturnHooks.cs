using System;
using System.Diagnostics;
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
	private static Subscription? _subscription;

	[ThreadStatic]
	private static bool _notifying;

	/// <summary>
	/// [TR] Bir Return nesnesi oluşturulduğunda çağrılacak delegate. Birden çok abone için += ve -= kullanın;
	/// düz atama önceki aboneleri siler.
	/// Hook'un fırlattığı istisna sonucu üreten koda ulaşmaz, <see cref="OnHookError"/>'a gider.
	/// Hook çalışırken aynı iş parçacığında üretilen sonuçlar yeniden bildirilmez; async hook'ta
	/// await sonrasında üretilenler bu korumanın dışındadır.
	/// <para></para>
	/// [EN] Delegate invoked when a Return object is created. Use += and -= for multiple subscribers;
	/// plain assignment removes the previous ones.
	/// An exception thrown by the hook does not reach the code that created the result, it goes to <see cref="OnHookError"/>.
	/// Results created on the same thread while the hook runs are not reported again; results created
	/// after an await in an async hook are outside this protection.
	/// </summary>
	public static Action<IReturn>? OnCreated
	{
		get => _subscription?.Handler;
		set => _subscription = value is null ? null : new Subscription(value);
	}

	/// <summary>
	/// [TR] Hook istisna fırlatırsa çağrılır. Boşsa istisna System.Diagnostics.Trace'e yazılır.
	/// <para></para>
	/// [EN] Invoked when a hook throws. When empty, the exception is written to System.Diagnostics.Trace.
	/// </summary>
	public static Action<Exception, IReturn>? OnHookError { get; set; }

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
		var subscription = _subscription;
		if (subscription is not null)
			Notify(subscription, result);
	}

	private static void Notify(Subscription subscription, IReturn result)
	{
		if (_notifying)
			return;

		_notifying = true;
		try
		{
			foreach (var handler in subscription.Handlers)
			{
				try { handler(result); }
				catch (Exception ex) { ReportHookError(ex, result); }
			}
		}
		finally
		{
			_notifying = false;
		}
	}

	private static void ReportHookError(Exception exception, IReturn result)
	{
		try
		{
			if (OnHookError is { } onError)
				onError(exception, result);
			else
				Trace.TraceError("ReturnHooks.OnCreated: {0}", exception);
		}
		catch
		{
			// Hata bildirimi de başarısızsa yapılacak bir şey yok; sonucu üreten kod etkilenmemeli.
		}
	}

	// GetInvocationList her çağrıda dizi ayırır; aboneler atama anında bir kez açılır.
	private sealed class Subscription
	{
		public Subscription(Action<IReturn> handler)
		{
			Handler = handler;
			Handlers = Array.ConvertAll(handler.GetInvocationList(), static d => (Action<IReturn>)d);
		}

		public Action<IReturn> Handler { get; }

		public Action<IReturn>[] Handlers { get; }
	}
}
