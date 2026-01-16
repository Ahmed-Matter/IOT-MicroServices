using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensor.DTO.Classes
{
    public class TimeSeriesDto
    {
        public string SensorId { get; set; } = null!;

        public DateTime RecTime { get; set; }

        public string? Value { get; set; }

        public string? Unit { get; set; }

        public DateTime ReceivedAt { get; set; }
    }
}
