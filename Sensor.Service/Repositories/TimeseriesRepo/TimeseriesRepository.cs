using Sensor.DataAccess.DBContexts;
using Sensor.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensor.Service.Repositories.TimeseriesRepo
{
    public class TimeseriesRepository : ITimerseries
    {
        private readonly SensorDBcontext _DBcontext;

        public TimeseriesRepository(SensorDBcontext sensorDBcontext)
        {
            _DBcontext = sensorDBcontext;
        }

        public async Task<bool> AddRecord(TimeSeries timeSeries)
        {
            await _DBcontext.TimeSeries.AddAsync(timeSeries);
            await _DBcontext.SaveChangesAsync();

            return true;
        }
    }
}
