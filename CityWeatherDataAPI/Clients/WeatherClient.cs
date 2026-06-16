using CityWeatherDataAPI.Models;

namespace CityWeatherDataAPI.Clients
{
    public class WeatherClient : IWeatherClient
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public WeatherClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<WeatherResponse> GetAsync(string city)
        {
            var appId = _configuration["WeatherOrg:AppId"];
            var httpAddress = $"weather?q={city}&appid={appId}&units=metric";
            var response = await _httpClient.GetFromJsonAsync<WeatherResponse>(httpAddress);
            return response;
        }
    }
}
