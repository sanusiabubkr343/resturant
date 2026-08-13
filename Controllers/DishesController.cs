using MediatR;
using Microsoft.AspNetCore.Mvc;
using Resturants.Application.Dishes.Commands.CreateDish;
using Resturants.Application.Dishes.Commands.DeleteDish;
using Resturants.Application.Dishes.Dtos;
using Resturants.Application.Dishes.Queries;
using Resturants.Domain.Entities;

namespace Resturants.API.Controllers;

[Route("api/resturants/{resturantId}/dishes")]
[ApiController]
public class DishesController(IMediator mediator):ControllerBase
{
  [HttpPost]
  public async Task<ActionResult<DishDto>> CreateDish([FromRoute] int resturantId, CreateDishCommand command)
  {
    command.ResturantId = resturantId;
    var dish = await mediator.Send(command);
    return CreatedAtAction(nameof(GetDishById), new { resturantId, dishId = dish.Id }, dish);

  }

  [HttpGet("{dishId}")]
  public async Task<ActionResult<DishDto>> GetDishById([FromRoute] int resturantId, [FromRoute] int dishId)
  {
      var dish = await mediator.Send(new GetDishByIdQuery(resturantId, dishId));
      return Ok(dish);
  }
  [HttpGet]
  public async Task<ActionResult<IEnumerable<DishDto>>> GetDishes([FromRoute] int resturantId)
  {
      var dishes = await mediator.Send(new GetAlllDishesQuery(resturantId));
      return Ok(dishes);

  }

  [HttpDelete]
  public async Task<ActionResult<DishDto>> DeleteDishByID([FromRoute] int resturantId, int dishId)
  {
      var dish = await mediator.Send(new DeleteDishByIdCommand(resturantId, dishId));
      return NoContent();

  }
}