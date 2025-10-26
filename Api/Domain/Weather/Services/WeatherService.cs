using Api.Domain.Weather.Models;
using Microsoft.Extensions.Logging;

namespace Api.Domain.Weather.Services;

public class WeatherService : IWeatherService
{
    private readonly ILogger<WeatherService> _logger;
    
    private static readonly string[] Summaries = 
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    public WeatherService(ILogger<WeatherService> logger)
    {
        _logger = logger;
    }

    public IEnumerable<WeatherForecast> GetForecast(int days = 5)
    {
        _logger.LogInformation("Getting weather forecast for {Days} days", days);
        
        var forecast = Enumerable.Range(1, days).Select(index =>
            new WeatherForecast
            (
                DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                Random.Shared.Next(-20, 55),
                Summaries[Random.Shared.Next(Summaries.Length)]
            ))
            .ToArray();
        
        _logger.LogInformation("Weather forecast generated successfully with {Count} entries", forecast.Length);
        
        return forecast;
    }
}
