using MediatR;
using Resturants.Application.Dishes.Dtos;

namespace Resturants.Application.Dishes.Queries;

public class GetAlllDishesQuery(int ResturantId):IRequest<IEnumerable<DishDto>>
{
  public int ResturantId { get;}=ResturantId;
}