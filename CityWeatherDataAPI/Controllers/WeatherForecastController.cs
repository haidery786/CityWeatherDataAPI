using CityWeatherDataAPI.Exceptions;
using CityWeatherDataAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CityWeatherDataAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly IWeatherService _weatherService;

        public WeatherForecastController(IWeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        [HttpGet("{city}")]
        public async Task<IActionResult> Get(string city)
        {
            if (string.IsNullOrWhiteSpace(city)) 
            {
                return BadRequest(new
                {
                    error = "City name is required."
                });
            }
            
            try
            {
                var result = await _weatherService.GetWeatherAsync(city);
                return Ok(result);
            }
            catch(WeatherNotFoundException ex)
            {
                return NotFound(new
                {
                    error = ex.Message,
                });
            }
            catch
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    error = "Weather service unavailable."
                });
            }
        }
    }
}
