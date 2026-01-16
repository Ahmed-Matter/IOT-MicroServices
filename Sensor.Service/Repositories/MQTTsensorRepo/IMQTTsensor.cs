using Sensor.DTO.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensor.Service.Repositories.MQTTsensorRepo
{
    public interface IMQTTsensor
    {
        Task<MQTTPayload> SensorData();
    }
}
