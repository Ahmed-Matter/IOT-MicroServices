using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Protocol;
using Sensor.DTO.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Sensor.Service.Repositories.MQTTsensorRepo
{
    public class MQTTRepo : IMQTTsensor
    {

        public async Task<MQTTPayload> SensorData()
        {
            

            var factory = new MqttFactory();
            var client = factory.CreateMqttClient();

            var options = new MqttClientOptionsBuilder()
                .WithClientId($"sensor-{Guid.NewGuid()}")
                .WithTcpServer("broker.freemqtt.com", 1883)
                .WithCredentials("freemqtt", "public")
                .WithCleanSession()
                .Build();

            await client.ConnectAsync(options);

            Console.WriteLine("Sensor connected to MQTT broker.");

            var sensorId = "TEMP-001";
            var random = new Random();

            while (true)
            {
                var payload = new MQTTPayload
                {
                    sensorId = sensorId,
                    timestamp = DateTime.UtcNow,
                    value = Math.Round(20 + random.NextDouble() * 10, 2),
                    unit = "C"
                };

                var message = new MqttApplicationMessageBuilder()
                .WithTopic($"sensors/{sensorId}/readings")
                .WithPayload(JsonSerializer.Serialize(payload))
                .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
                .Build();       

                await client.PublishAsync(message);

                Console.WriteLine($"Sent reading: {JsonSerializer.Serialize(payload)}");

                await Task.Delay(TimeSpan.FromMinutes(1)); // 1 reading per minute

                return payload;
            }

        }
    }
}
