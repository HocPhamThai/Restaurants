using System.ComponentModel.DataAnnotations;

namespace Restaurants.Application.Restaurants.Dtos
{
    public class CreateRestaurantDto
    {
        //[StringLength(100, MinimumLength = 3, ErrorMessage = "Please enter a valid name with 3 to 100 characters.")]
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        //[Required(ErrorMessage = "Insert a valid category.")]
        public string Category { get; set; } = default!;
        public bool HasDelivery { get; set; }

        //[EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string? ContactEmail { get; set; }
        //[Phone(ErrorMessage = "Please enter a valid contact number.")]
        public string? ContactNumber { get; set; }

        public string? City { get; set; }
        public string? Street { get; set; }
        //[RegularExpression(@"^\d{2}-\d{3}$", ErrorMessage = "Please enter a valid postal code in the format XX-XXX.")]
        public string? PostalCode { get; set; }
    }
}
