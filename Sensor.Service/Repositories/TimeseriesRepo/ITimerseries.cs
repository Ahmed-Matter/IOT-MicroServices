using Sensor.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensor.Service.Repositories.TimeseriesRepo
{
    public interface ITimerseries
    {
        Task<bool> AddRecord(TimeSeries timeSeries);
    }
}
