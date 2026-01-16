using Grpc.Net.Client;
using MQTTnet;
using MQTTnet.Client;
using Sensor.DTO.Classes;
using Sensors.Grpc;
using System.Text;
using System.Text.Json;

namespace Sensor.Simulation
{
    public static class Device
    {
        public static async Task<string> TestConnection()
        {


            var factory = new MqttFactory();
            var client = factory.CreateMqttClient();

            var options = new MqttClientOptionsBuilder()
                .WithClientId("test-client")
                .WithTcpServer("broker.freemqtt.com", 1883)
                .WithCredentials("freemqtt", "public")
                .WithCleanSession()
                .Build();

            await client.ConnectAsync(options);

            return "Connected successfully!";

        }

        public static async Task<IngestResponse> sendReading()
        {
            var channel = GrpcChannel.ForAddress("https://localhost:7018");
            var client = new SensorIngestion.SensorIngestionClient(channel);

            var response = await client.SendReadingAsync(new SensorReading
            {
                SensorId = "TEMP-001",
                TimestampUtc = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                Value = 26.5,
                Unit = "C"
            });

            Console.WriteLine(response.Message);

            return response;
        }
    }
}
