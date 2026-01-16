using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Sensor.DataAccess.DBContexts;
using Sensor.MQTTworker;
using Sensor.Service.Repositories.MQTTsensorRepo;
using Sensor.Service.Repositories.TimeseriesRepo;

var host = Host.CreateDefaultBuilder(args)
                .UseWindowsService()

    .ConfigureServices((context, services) =>
    {

        services.AddHostedService<Worker>();
        services.AddDbContext<SensorDBcontext>(options =>
              options.UseSqlServer(context.Configuration.GetConnectionString("SensorDBConnection"), option => option.EnableRetryOnFailure()));
        services.AddScoped<ITimerseries, TimeseriesRepository>();
        services.AddScoped<IMQTTsensor, MQTTRepo>();
        

    })
    .Build();



await host.RunAsync();
