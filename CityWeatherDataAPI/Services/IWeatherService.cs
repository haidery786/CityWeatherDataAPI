using CityWeatherDataAPI.DTOs;

namespace CityWeatherDataAPI.Services
{
    public interface IWeatherService
    {
        Task<WeatherResult> GetWeatherAsync(string city);
    }
}