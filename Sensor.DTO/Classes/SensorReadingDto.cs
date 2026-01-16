using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensor.DTO.Classes
{
    public class SensorReadingDto
    {
        public string SensorId { get; set; }
        public DateTime TimestampUtc { get; set; }
        public double Value { get; set; }
        public string Unit { get; set; }
    }
}
