using AutoMapper;
using Sensor.DataAccess.Models;
using Sensor.DTO.Classes;
using Sensor.Service.Repositories.TimeseriesRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensor.Contacts.MappingProfile
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<TimeSeries,TimeSeriesDto>().ReverseMap();
        }
    }
}
