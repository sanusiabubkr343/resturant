using MediatR;

namespace Resturants.Application.User.Commands;

public class UpdateUserCommand:IRequest
{
    public DateOnly? DateOfBirth { get; set; }
    public string? Nationality { get; set; }
}