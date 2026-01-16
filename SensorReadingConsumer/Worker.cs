using Microsoft.AspNetCore.Connections;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Sensor.Contacts;
using System.Text;
using System.Text.Json;

public class Worker : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = "localhost"
        };

        var connection = await factory.CreateConnectionAsync();
        var channel =await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: "sensor-readings",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (sender, eventArgs) =>
        {
            var body = eventArgs.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            Console.WriteLine($"Received: {message}");

            // Deserialize if needed
            // var reading = JsonSerializer.Deserialize<SensorReadingDto>(message);

            await Task.CompletedTask;
        };

        await channel.BasicConsumeAsync(
            queue: "sensor-readings",
            autoAck: true,
            consumer: consumer);

        Console.WriteLine("Waiting for messages...");
        Console.ReadLine();
    }
}
