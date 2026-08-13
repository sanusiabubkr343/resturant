using FluentValidation;

namespace Resturants.Application.Resturants.Commands.UpdateResturant;

public class UpdateResturantCommandValidator:AbstractValidator<UpdateResturantCommand>

{


    public UpdateResturantCommandValidator()
    {
        RuleFor(x => x.Name)
            .MinimumLength(3)
            .MaximumLength(50)
            .When(x => x.Name != null);

        RuleFor(x => x.Description)
            .MinimumLength(3)
            .MaximumLength(50)
            .When(x => x.Description != null);
    }

}