using Restaurants.Infrastructure.Extensions;
using Restaurants.API.Controllers;
using Restaurants.Infrastructure.Seeders;
using System.Threading.Tasks;
namespace Restaurants.API;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();

        builder.Services.AddScoped<IWeatherForecastService, WeatherForecastService>();

        builder.Services.AddInfrastructure(builder.Configuration);

        var app = builder.Build();

        var scope = app.Services.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<IRestaurantSeeder>();

        await seeder.Seed();
        // Configure the HTTP request pipeline.

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}
