#pragma warning disable CS1591
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Return.Abstract;
using Return.Hooks;

namespace Return.Logging;

/// <summary>
/// [TR] IHostedService olarak çalışan otomatik loglama başlatıcısı.
/// DI container hazır olduktan sonra ReturnHooks.OnCreated'a abone olur, durunca yalnız kendi aboneliğini kaldırır.
/// Kanca süreç genelindedir: aynı süreçte iki host çalışıyorsa ikisi de bütün sonuçları loglar.
/// <para></para>
/// [EN] Auto-logging initializer running as IHostedService.
/// Subscribes to ReturnHooks.OnCreated once the DI container is ready and removes only its own subscription on stop.
/// The hook is process-wide: when two hosts run in one process, both log every result.
/// </summary>
public class ReturnLoggingService : IHostedService
{
	// OnCreated'a ekleme ve çıkarma atomik değildir.
	private static readonly object _hookLock = new();

	private readonly IReturnLogger _logger;
	private readonly ReturnLoggingOptions _options;
	private readonly Action<IReturn> _onCreated;
	private bool _isSubscribed;

	public ReturnLoggingService(IReturnLogger logger, ReturnLoggingOptions options)
	{
		_logger = logger;
		_options = options;
		_onCreated = OnReturnCreated;
	}

	public Task StartAsync(CancellationToken cancellationToken)
	{
		ReturnLogExtensions.SetLogger(_logger);

		lock (_hookLock)
		{
			if (_options.EnableAutoLogging && !_isSubscribed)
			{
				ReturnHooks.OnCreated += _onCreated;
				_isSubscribed = true;
			}
		}

		return Task.CompletedTask;
	}

	public Task StopAsync(CancellationToken cancellationToken)
	{
		lock (_hookLock)
		{
			if (_isSubscribed)
			{
				ReturnHooks.OnCreated -= _onCreated;
				_isSubscribed = false;
			}
		}

		ReturnLogExtensions.ClearLogger(_logger);
		return Task.CompletedTask;
	}

	// Logger'ın fırlattığı istisnayı ReturnHooks yakalar ve OnHookError'a bildirir.
	private void OnReturnCreated(IReturn result)
	{
		if (ShouldAutoLog(result))
			_logger.Log(result);
	}

	private bool ShouldAutoLog(IReturn result)
	{
		if (result.Severity < _options.AutoLogMinSeverity)
			return false;

		try
		{
			return _options.Filter?.Invoke(result) ?? true;
		}
		catch (Exception ex)
		{
			// Hatalı filtre yüzünden hata kaydı kaybolmasın.
			Trace.TraceError("ReturnLoggingOptions.Filter threw, the result is logged: {0}", ex);
			return true;
		}
	}
}
