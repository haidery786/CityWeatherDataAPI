using CityWeatherDataAPI.Clients;
using CityWeatherDataAPI.DTOs;
using CityWeatherDataAPI.Exceptions;
using System.Globalization;

namespace CityWeatherDataAPI.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly IWeatherClient _weatherClient;

        public WeatherService(IWeatherClient weatherClient)
        {
            _weatherClient = weatherClient;
        }

        public async Task<WeatherResult> GetWeatherAsync(string city)
        {
            var weather = await _weatherClient.GetAsync(city);

            if (weather == null)
            {
                throw new WeatherNotFoundException(city);
            }

            return new WeatherResult
            {
                Date = DateTime.Now,
                City = weather.name,
                Description = weather.weather.First().description,
                Celsius = weather.main.temp,
                Fahrenheit = CelsiusToFahrenheit(weather.main.temp),
                Sunrise = GetFormattedTimeByUnixTimeStamp(weather.sys.sunrise),
                Sunset = GetFormattedTimeByUnixTimeStamp(weather.sys.sunset)
            };
        }

        private double CelsiusToFahrenheit(double celsius)
        {
            return ((celsius * 9.0) / 5.0) + 32.0;
        }

        private string GetFormattedTimeByUnixTimeStamp(long unixTimestamp)
        {
            DateTimeOffset utcDateTime = DateTimeOffset.FromUnixTimeSeconds(unixTimestamp);

            // Convert to local time
            DateTime localTime = utcDateTime.ToLocalTime().DateTime;

            // Format output (HH:mm:ss for 24-hour time)
            return localTime.ToString("h:mm tt", CultureInfo.InvariantCulture);
        }
    }
}
