using Sensors.Grpc;
using Microsoft.AspNetCore.Authorization;
using Grpc.Core;

[Authorize(Policy = "ServiceOnly")]
public class SensorIngestionGrpcService
    : SensorIngestion.SensorIngestionBase
{
    private readonly ILogger<SensorIngestionGrpcService> _logger;

    public SensorIngestionGrpcService(ILogger<SensorIngestionGrpcService> logger)
    {
        _logger = logger;
        _logger.LogInformation("SensorIngestionGrpcService created");
    }
    public override Task<IngestResponse> SendReading(
        SensorReading request,
        ServerCallContext context)
    {
        var v= request.Value;
        _logger.LogInformation(
           $"Received reading from { request.SensorId} value={request.Value}");
        return Task.FromResult(new IngestResponse
        {
            Success = true,
            Message = $"Received {request.SensorId}"
        });
    }
}
