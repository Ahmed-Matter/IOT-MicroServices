using Sensor.DataAccess.Models;
using Sensor.DTO.Classes;
using Sensor.Service.Repositories.MQTTsensorRepo;
using Sensor.Service.Repositories.TimeseriesRepo;

namespace Sensor.MQTTworker
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IServiceScopeFactory _serviceScope;
      

        public Worker(ILogger<Worker> logger,IServiceScopeFactory serviceScope)
        {
            _logger = logger;
            _serviceScope = serviceScope;
            
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using (var scope = _serviceScope.CreateScope())
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    var serviceRequests = scope.ServiceProvider.GetRequiredService<IMQTTsensor>();
                    if (_logger.IsEnabled(LogLevel.Information))
                    {
                        _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                        var reading = await serviceRequests.SensorData();
                        if (reading != null)
                        {
                            TimeSeries timeSeriesDto = new TimeSeries
                            {
                                ReceivedAt = DateTime.UtcNow,
                                RecTime = reading.timestamp,
                                SensorId = reading.sensorId,
                                Unit = reading.unit,
                                Value = reading.value.ToString()
                            };

                            var timeSeriesRequests = scope.ServiceProvider.GetRequiredService<ITimerseries>();
                            await timeSeriesRequests.AddRecord(timeSeriesDto);
                            
                            

                        }

                    }
                    await Task.Delay(1000, stoppingToken);
                }
            }
           
        }
    }
}
