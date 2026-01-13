using AutoMapper;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants
{
    public class RestaurantsService(IRestaurantRepository restaurantRepository, ILogger<RestaurantsService> logger, IMapper mapper) : IRestaurantsService
    {
        public async Task<IEnumerable<RestaurantDto>> GetAllRestaurantsAsync()
        {
            logger.LogInformation("Getting all restaurants");
            var restaurants = await restaurantRepository.GetAllAsync();
            
            var restaurantDtos = mapper.Map<IEnumerable<RestaurantDto>>(restaurants);
            return restaurantDtos!;
        }

        public async Task<RestaurantDto?> GetRestaurantByIdAsync(int id)
        {
            logger.LogInformation("Getting restaurant by ID: {id}", id);
            var restaurant = await restaurantRepository.GetByIdAsync(id);

            var restaurantDto = mapper.Map<RestaurantDto?>(restaurant);
            return restaurantDto;
        }

        public async Task<int> Create(CreateRestaurantDto createRestaurantDto)
        {
            logger.LogInformation("Creating a new restaurant");
            var restaurant = mapper.Map<Restaurant>(createRestaurantDto);
            var id = await restaurantRepository.Create(restaurant);

            return id;
        }
    }
}
