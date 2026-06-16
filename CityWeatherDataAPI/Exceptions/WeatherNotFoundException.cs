namespace CityWeatherDataAPI.Exceptions
{
    [Serializable]
    internal class WeatherNotFoundException : Exception
    {
        public WeatherNotFoundException()
        {
        }

        public WeatherNotFoundException(string? city) : base($"Weather is not found for {city}")
        {
        }

        public WeatherNotFoundException(string? city, Exception? innerException) : base(city, innerException)
        {
        }
    }
}