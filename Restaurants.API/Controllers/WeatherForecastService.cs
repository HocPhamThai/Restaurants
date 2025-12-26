namespace Restaurants.API.Controllers
{
    public class WeatherForecastService : IWeatherForecastService
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        public IEnumerable<WeatherForecast> Get(int count, int minTemparature, int maxTemparature)
        {
            return [.. Enumerable.Range(1, count).Select(index => new WeatherForecast
                {
                    Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    TemperatureC = Random.Shared.Next(minTemparature, maxTemparature + 1),
                    Summary = Summaries[Random.Shared.Next(Summaries.Length)]
                })
            ];
        }
    }
}
