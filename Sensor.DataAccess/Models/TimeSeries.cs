using System;
using System.Collections.Generic;

namespace Sensor.DataAccess.Models;

public partial class TimeSeries
{
    public int Id { get; set; }

    public string SensorId { get; set; } = null!;

    public DateTime RecTime { get; set; }

    public string? Value { get; set; }

    public string? Unit { get; set; }

    public DateTime ReceivedAt { get; set; }
}
