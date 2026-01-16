using MQTTnet;
using MQTTnet.Client;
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

    }
}
