using Api.Domain.Weather.Services;

namespace Api.Endpoints;

public static class WeatherEndpoints
{
    public static void MapWeatherEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/weatherforecast", (IWeatherService weatherService) =>
        {
            var forecast = weatherService.GetForecast();
            return forecast;
        })
        .WithName("GetWeatherForecast");
    }
}
