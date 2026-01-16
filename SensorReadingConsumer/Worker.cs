using Sensor.Contacts.Events;
using Sensor.Contacts.Interfaces;
using Sensor.Contacts.Interfaces.EventBusRepo;
using Sensor.Contacts.Interfaces.GenericRepo;
using Sensor.DTO.Classes;

namespace SensorReadingConsumer
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IEventBus _eventBus;

        public Worker(ILogger<Worker> logger, IEventBus eventBus)
        {
            _logger = logger;
            _eventBus = eventBus;
        }

        private readonly IRepository<SensorReadingDto> _repository;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var evt in _eventBus.ConsumeAsync<SensorReadingEvent>())
            {
                await _repository.SaveAsync(evt);
            }
        }
    }
}
