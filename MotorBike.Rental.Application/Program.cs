using MotorBike.Rental.Application.Configurations;
using MotorBike.Rental.Application.Extensions;
using MotorBike.Rental.Application.Middleware;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Host.UseSerilog((context, loggerConfig) =>
    loggerConfig.ReadFrom.Configuration(context.Configuration));

builder.Services
    .ConfigCors()
    .ConfigureDependencyInjection()
    .ConfigEfCore(builder.Configuration)
    .ConfigMessaging(builder.Configuration);

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "MotorBike Rental API V1");
    c.RoutePrefix = string.Empty;
});
app.UseMiddleware<RequestLogContextMiddleware>();
app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.MapControllers();

app.ExecuteMigration();

app.Run();