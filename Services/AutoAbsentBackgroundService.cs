using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using EmployeeManagement.Services;

namespace EmployeeManagement.Services
{
    public class AutoAbsentBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<AutoAbsentBackgroundService> _logger;

        public AutoAbsentBackgroundService(IServiceProvider serviceProvider, ILogger<AutoAbsentBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Auto Absent Background Service is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;
                // Run daily at 23:55 (11:55 PM)
                var runTime = new DateTime(now.Year, now.Month, now.Day, 23, 55, 0);
                if (now > runTime)
                {
                    runTime = runTime.AddDays(1);
                }

                var delay = runTime - now;
                _logger.LogInformation($"Auto Absent Background Service scheduled to run in {delay.TotalHours:F2} hours (at {runTime}).");

                try
                {
                    await Task.Delay(delay, stoppingToken);
                    
                    _logger.LogInformation("Auto Absent Background Service is executing daily check.");
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var attendanceService = scope.ServiceProvider.GetRequiredService<IAttendanceService>();
                        await attendanceService.AutoMarkAbsentsAsync();
                    }
                    _logger.LogInformation("Auto Absent Background Service successfully executed daily check.");
                }
                catch (TaskCanceledException)
                {
                    _logger.LogInformation("Auto Absent Background Service is stopping.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred executing Auto Absent Background Service.");
                    // On error, wait 1 hour before retrying to prevent rapid loops
                    await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
                }
            }
        }
    }
}
