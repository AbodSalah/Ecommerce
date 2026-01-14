using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ProjectBase.Services.IServices;

namespace ProjectBase.Services.BackgroundServices
{
    public class PromotionActivationWorker : BackgroundService
    {
        private readonly ILogger<PromotionActivationWorker> _logger;
        private readonly IServiceProvider _provider;
        private readonly TimeSpan _interval;

        public PromotionActivationWorker(
            ILogger<PromotionActivationWorker> logger,
            IServiceProvider provider,
            TimeSpan? interval = null)
        {
            _logger = logger;
            _provider = provider;
            _interval = interval ?? TimeSpan.FromSeconds(60);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("PromotionActivationWorker started with interval {Interval}s", _interval.TotalSeconds);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _provider.CreateScope();
                    var svc = scope.ServiceProvider.GetRequiredService<IPromotionService>();
                    var now = DateTime.UtcNow;
                    var (a, d) = await svc.SyncStatusesNowAsync(now);
                    if (a > 0 || d > 0)
                        _logger.LogInformation("Promotion sync: Activated={A}, Deactivated={D}", a, d);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while syncing promotions");
                }

                try { await Task.Delay(_interval, stoppingToken); } catch { }
            }
        }
    }
}
