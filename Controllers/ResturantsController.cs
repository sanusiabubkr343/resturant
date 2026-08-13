using System.Collections;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Resturants.Application.Resturants.Commands.CreateResturant;
using Resturants.Application.Resturants.Commands.DeleteResturant;
using Resturants.Application.Resturants.Commands.UpdateResturant;
using Resturants.Application.Resturants.Dtos;
using Resturants.Application.Resturants.Queries.GetAllResturants;
using Resturants.Application.Resturants.Queries.GetResturantById;
using Resturants.Domain.Constants;

namespace Resturants.API.Controllers;


[ApiController]
[Route("api/resturants")]
[Authorize]

public class ResturantsController : ControllerBase
{
    private readonly IMediator  _mediator;

    public ResturantsController( IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]

    public async Task<ActionResult<IEnumerable<ResturantDto>>> GetAll([FromQuery] GetAllResturantQuery query)
    {
        var resturants = await _mediator.Send(new GetAllResturantQuery());

        return Ok(resturants);
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Route("{id:int}")]
    public async Task<ActionResult<ResturantDto>> GetById([FromRoute]int id)
    {
        var resturants =await _mediator.Send(new GetResturantByIdQuery(id));

        return Ok(resturants);
    }


    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult> Create([FromBody]CreateResturantCommand command)
    {
        var resturantId = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = resturantId }, resturantId);
    }

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Route("{id:int}")]
    public async Task<ActionResult> DeleteById ([FromRoute]int id)
    {
           await _mediator.Send(new DeleteResturantCommand(id));
            return NoContent();

    }

    [HttpPatch]
    [ProducesResponseType(StatusCodes.Status204NoContent)]

    [Route("{id:int}")]
    public async Task<ActionResult> Update ([FromRoute]int id, [FromBody]UpdateResturantCommand command)
    {
        command.Id = id;
       await _mediator.Send(command);

        return NoContent();
    }




}