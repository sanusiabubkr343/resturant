using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Resturants.Application.User.Commands;
using Resturants.Application.User.Commands.AssignUserRole;
using Resturants.Application.User.Commands.UnAssignUserRole;
using Resturants.Domain.Constants;

namespace Resturants.API.Controllers;


[ApiController]
[Route("api/identity")]
public class IdentityController:ControllerBase
{

    private readonly IMediator  _mediator;

    public IdentityController( IMediator mediator)
    {
        _mediator = mediator;
    }

   [HttpPatch("user")]
   [Authorize]
    public async Task<IActionResult> UpdateUserDetail( UpdateUserCommand command)
    {
        await _mediator.Send(command);
        return NoContent();
    }


    [HttpPost("userRole")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> AssignUserRole( AssignUserRoleCommand command)
    {
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("userRole")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> UnAssignRole( UnAssignUserRoleCommand command)
    {
        await _mediator.Send(command);
        return NoContent();
    }
}