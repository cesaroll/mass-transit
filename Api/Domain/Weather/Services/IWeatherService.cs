using Api.Domain.Weather.Models;

namespace Api.Domain.Weather.Services;

public interface IWeatherService
{
    IEnumerable<WeatherForecast> GetForecast(int days = 5);
}
