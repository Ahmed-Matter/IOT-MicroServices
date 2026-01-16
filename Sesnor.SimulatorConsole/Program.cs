using Grpc.Core;
using Grpc.Net.Client;
using MQTTnet;
using MQTTnet.Client;
using Sensor.DTO.Classes;
using Sensors.Grpc;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Sensor.Simulation
{
    public static class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            // Program execution starts from here
            await sendReading();
        }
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
            var token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJhcGktZ2F0ZXdheSIsInR5cCI6InNlcnZpY2UiLCJzY29wZSI6InNlbnNvci5pbmdlc3QiLCJleHAiOjE3Njg0NTgwNTAsImlzcyI6Imh0dHBzOi8vYXV0aC5zZW5zb3JzLmxvY2FsIiwiYXVkIjoic2Vuc29yLWluZ2VzdGlvbiJ9.DTQxUpp60llIXlKtO1SVy38tcD36azdhUrEr5NM1zcc";

            var channel = GrpcChannel.ForAddress("https://localhost:7018");

            var headers = new Metadata
                {
                    { "Authorization", $"Bearer {token}" }
                };

            var client = new SensorIngestion.SensorIngestionClient(channel);

            var response = await client.SendReadingAsync(
                new SensorReading
                {
                    SensorId = "TEMP-001",
                    TimestampUtc = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                    Value = 26.5,
                    Unit = "C"
                },
                headers
            );

            Console.WriteLine(response.Message);

            return response;
        }
    }
}
