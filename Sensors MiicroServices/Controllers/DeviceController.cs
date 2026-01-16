using Grpc.Net.Client;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sensor.Service.Repositories.MQTTsensorRepo;
using Sensor.Simulation;
using Sensors.Grpc;

namespace Sensors_MiicroServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeviceController : ControllerBase
    {
        private readonly IMQTTsensor _mQTTsensor;

        public DeviceController(IMQTTsensor mQTTsensor)
        {
            _mQTTsensor = mQTTsensor;
        }
        [HttpGet]
        public async Task<IActionResult> TestConnection()
        {
            var res =await Device.TestConnection();
            return Ok(res);
        }

        [HttpGet("GetSensorData")]
        public async Task<IActionResult> sensorData()
        {
            var channel = GrpcChannel.ForAddress("https://localhost:7018");

            var client = new SensorIngestion.SensorIngestionClient(channel);

            var res = await _mQTTsensor.SensorData();
            return Ok(res);
        }
    }
}
