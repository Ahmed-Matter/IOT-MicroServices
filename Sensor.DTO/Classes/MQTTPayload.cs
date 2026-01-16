using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensor.DTO.Classes
{
    public class MQTTPayload
    {
        public string sensorId { get; set; }
        public DateTime timestamp { get; set; }
        public double value { get; set; }
        public string unit { get; set; }
    }
}
