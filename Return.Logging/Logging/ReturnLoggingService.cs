#pragma warning disable CS1591
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Return.Abstract;
using Return.Hooks;

namespace Return.Logging;

/// <summary>
/// [TR] IHostedService olarak çalışan otomatik loglama başlatıcısı.
/// DI container hazır olduktan sonra ReturnHooks.OnCreated hook'unu ayarlar.
/// <para></para>
/// [EN] Auto-logging initializer running as IHostedService.
/// Sets up the ReturnHooks.OnCreated hook after the DI container is ready.
/// </summary>
public class ReturnLoggingService : IHostedService
{
	private readonly IReturnLogger _logger;
	private readonly ReturnLoggingOptions _options;

	public ReturnLoggingService(IReturnLogger logger, ReturnLoggingOptions options)
	{
		_logger = logger;
		_options = options;
	}

	public Task StartAsync(CancellationToken cancellationToken)
	{
		ReturnLogExtensions.SetLogger(_logger);

		if (_options.EnableAutoLogging)
		{
			ReturnHooks.OnCreated = result =>
			{
				if (ShouldAutoLog(result))
				{
					_logger.Log(result);
				}
			};
		}

		return Task.CompletedTask;
	}

	public Task StopAsync(CancellationToken cancellationToken)
	{
		if (_options.EnableAutoLogging)
		{
			ReturnHooks.OnCreated = null;
		}

		return Task.CompletedTask;
	}

	private bool ShouldAutoLog(IReturn result)
	{
		if (result.Severity < _options.AutoLogMinSeverity)
			return false;

		if (_options.Filter != null && !_options.Filter(result))
			return false;

		return true;
	}
}
