using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

//using Sensor.API.Services;
using Sensor.Service.Repositories.MQTTsensorRepo;
using Sensor.Simulation;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "https://auth.sensors.local",

            ValidateAudience = true,
            ValidAudience = "sensor-ingestion",

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("THIS_IS_A_VERY_LONG_AND_SECURE_SECRET_KEY_123456!and_again_it_is_very_big_secret_key"))
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ServiceOnly", policy =>
    {
        policy.RequireClaim("typ", "service");
        policy.RequireClaim("scope", "sensor.ingest");
    });
});

builder.Services.AddGrpc();
builder.Services.AddGrpcReflection();
builder.Services.AddScoped<IMQTTsensor,MQTTRepo>();
builder.Services.AddControllers().AddNewtonsoftJson(options =>
    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore);
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapGrpcReflectionService();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapGrpcService<SensorIngestionGrpcService>().RequireAuthorization("ServiceOnly");
app.MapControllers();

app.Run();
