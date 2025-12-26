using Microsoft.AspNetCore.Mvc;

namespace Restaurants.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherForecastController : ControllerBase
{
    private readonly ILogger<WeatherForecastController> _logger;
    private readonly IWeatherForecastService _weatherForecastService;

    public WeatherForecastController(ILogger<WeatherForecastController> logger, IWeatherForecastService weatherForecastService)
    {
        _logger = logger;
        _weatherForecastService = weatherForecastService;
    }

    //[HttpGet]
    //[Route("{take}/example")]
    //public IEnumerable<WeatherForecast> Get([FromQuery]int max, [FromRoute]int take)
    //{
    //    var result = _weatherForecastService.Get().Take(take).ToArray();
    //    return result;
    //}

    [HttpPost]
    [Route("generate")]
    public IActionResult Generate([FromQuery]int count, [FromBody]TemperatureRequest weatherRequest)
    {
        if (count < 0 || weatherRequest.Min > weatherRequest.Max)
        {
            return BadRequest("Count has to be positive value, and max must be greater than the min value!!");
        }

        var result = _weatherForecastService.Get(count, weatherRequest.Min, weatherRequest.Max);

        return Ok(result);
    }

    public class TemperatureRequest
    {
        public int Min { get; set; }
        public int Max { get; set; }
    }

    //[HttpGet]
    //[Route("currentDay")]
    //public WeatherForecast GetCurrentDay()
    //{
    //    return _weatherForecastService.Get().First();
    //}


    [HttpPost]
    public IActionResult Hello([FromBody] string name)
    {
        return Ok($"Hello, {name}!");
    }
}
