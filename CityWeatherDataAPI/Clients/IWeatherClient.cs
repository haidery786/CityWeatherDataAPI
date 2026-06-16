using CityWeatherDataAPI.Models;

namespace CityWeatherDataAPI.Clients
{
    public interface IWeatherClient
    {
        Task<WeatherResponse> GetAsync(string city);
    }   
}