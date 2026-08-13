using FluentValidation;
using Resturants.Application.Resturants.Commands.CreateResturant;
using Resturants.Application.Resturants.Dtos;

namespace Resturants.Application.Resturants.validators;

public class CreateResturantCommandValidator:AbstractValidator<CreateResturantCommand>
{

   private readonly List<string> validCategories = ["Food", "Drinks"];
   public CreateResturantCommandValidator()
    {
        RuleFor(x=>x.Name).MinimumLength(3).MaximumLength(50);
        RuleFor(x=>x.Description).NotEmpty().WithMessage("Description is required");
        RuleFor(x=>x.Category).NotEmpty().WithMessage("Please select a category").Must(category => validCategories.Contains(category)).
            WithMessage("Invalid category");
        RuleFor(x=>x.ContactNumber).Matches(@"^\d{10}$");
        RuleFor(x=>x.ContactEmail).EmailAddress();
        RuleFor(x=>x.PostalCode).Matches(@"^\d{5}$");

    }
}