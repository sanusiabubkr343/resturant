using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Resturants.Domain.Exceptions;

namespace Resturants.Application.User.Commands.UnAssignUserRole;

public class UnAssignUserRoleCommandHandler:IRequestHandler<UnAssignUserRoleCommand>
{
    private readonly ILogger<UnAssignUserRoleCommandHandler> _logger;
    private readonly UserManager<Domain.Entities.User> _userManager;

    public UnAssignUserRoleCommandHandler(ILogger<UnAssignUserRoleCommandHandler> logger,
        UserManager<Domain.Entities.User> userManager)
    {
        _logger=logger;
        _userManager=userManager;
    }
    public async Task Handle(UnAssignUserRoleCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("About to unassign  {@request.UserEmail} role ");
        var user =  await _userManager.FindByEmailAsync(request.userEmail) ?? throw new NotFoundException(nameof(Domain.Entities.User),request.userEmail);
        await _userManager.RemoveFromRoleAsync(user,request.roleName);
    }
}