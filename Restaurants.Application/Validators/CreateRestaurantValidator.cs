using FluentValidation;
using Restaurants.Application.Restaurants.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurants.Application.Validators
{
    public class CreateRestaurantValidator : AbstractValidator<CreateRestaurantDto>
    {
        private readonly List<String> validCategories = new[] { "Italian", "Chinese", "Mexican", "Indian", "French" }.ToList();

        public CreateRestaurantValidator()
        {
            RuleFor(dto => dto.Name)
                .Length(3, 100)
                .WithMessage("Please enter a valid name with 3 to 100 characters.");

            RuleFor(dto => dto.Category)
                .NotEmpty()
                //.Must(validCategories.Contains)
                .WithMessage("Please enter a valid category.");
                //.Custom((category, context) =>
                //{
                //    if (!validCategories.Contains(category))
                //    {
                //        context.AddFailure("Please enter a valid category.");
                //    }
                //});

            RuleFor(dto => dto.ContactEmail)
                .EmailAddress()
                .WithMessage("Please enter a valid email address.");

            RuleFor(dto => dto.PostalCode)
                .Matches(@"^\d{2}-\d{3}$")
                .WithMessage("Please enter a valid postal code in the format XX-XXX.");
        }
    }
}