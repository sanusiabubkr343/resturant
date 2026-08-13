using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Resturants.Domain.Exceptions;

namespace Resturants.Application.User.Commands.AssignUserRole;

public class AssignUserRoleCommandHandler:IRequestHandler<AssignUserRoleCommand>
{
    private readonly ILogger _logger;
    private readonly UserManager<Domain.Entities.User> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AssignUserRoleCommandHandler(ILogger<AssignUserRoleCommandHandler> logger,
        RoleManager<IdentityRole> roleManager, UserManager<Domain.Entities.User> userManager)
    {
        _logger=logger;
        _roleManager=roleManager;
        _userManager=userManager;
    }

    public async Task Handle(AssignUserRoleCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Assigning role {@RoleName} to user {UserEmail}", request.RoleName, request.UserEmail);
        var user = await _userManager.FindByEmailAsync(request.UserEmail) ?? throw new NotFoundException(nameof(Domain.Entities.User),request.UserEmail);
        var role  = await _roleManager.FindByNameAsync(request.RoleName) ?? throw new NotFoundException(nameof(IdentityRole),request.RoleName);
        await _userManager.AddToRoleAsync(user,role.Name!);


    }



}