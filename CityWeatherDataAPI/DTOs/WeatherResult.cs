using System.Globalization;

namespace CityWeatherDataAPI.DTOs
{
    public class WeatherResult
    {
        public DateTime Date { get; set; }
        public string City { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double Fahrenheit { get; set; }
        public double Celsius { get; set; }
        public string Sunrise { get; set; } = string.Empty;
        public string Sunset { get; set; } = string.Empty;
    }
}
