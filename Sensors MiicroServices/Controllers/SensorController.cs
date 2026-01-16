using Microsoft.AspNetCore.Mvc;
using RabbitMQ.Client;
using Sensor.Contacts;
using Sensor.DTO.Classes;
using System.Text;
using System.Text.Json;

[ApiController]
[Route("api/sensors")]
public class SensorController : ControllerBase
{
    [HttpPost("publish")]
    public async Task<IActionResult> Publish(SensorReadingDto reading)
    {
        var factory = new ConnectionFactory
        {
            HostName = "localhost"
        };

        using var connection =await factory.CreateConnectionAsync();
        using var channel =await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: "sensor-readings",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(reading));

        await channel.BasicPublishAsync(
            exchange: "",
            routingKey: "sensor-readings",
            body: body);

        return Ok("Message published to RabbitMQ");
    }
}
