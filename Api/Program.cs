using Api.Endpoints;
using Api.Domain.Weather.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

try
{
    Log.Information("Starting Api application");

    // Add Serilog
    builder.Host.UseSerilog();

    // Add services to the container.
    // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
    builder.Services.AddOpenApi();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    // Register domain services
    builder.Services.AddScoped<IWeatherService, WeatherService>();

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment() || app.Environment.EnvironmentName == "Local")
    {
        app.MapOpenApi();
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseSerilogRequestLogging();

    app.UseHttpsRedirection();

    app.MapWeatherEndpoints();

    Log.Information("Api application started successfully");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Api application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
