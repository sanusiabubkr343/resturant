using MediatR;
using Resturants.Domain.Entities;

namespace Resturants.Application.Dishes.Commands.DeleteDish;

public record DeleteDishByIdCommand( int resturantId, int dishId): IRequest<Unit>
{

}