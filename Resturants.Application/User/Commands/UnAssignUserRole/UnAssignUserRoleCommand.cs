using MediatR;

namespace Resturants.Application.User.Commands.UnAssignUserRole;

public class UnAssignUserRoleCommand:IRequest<Unit>, IRequest
{
    public required string  userEmail { get; set; }
    public required string  roleName { get; set; }
}