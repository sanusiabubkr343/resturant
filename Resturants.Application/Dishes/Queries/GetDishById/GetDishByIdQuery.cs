using MediatR;
using Resturants.Application.Dishes.Dtos;


public class GetDishByIdQuery(int resturantId,int dishId):IRequest<DishDto>

{
    public int dishId { get; } = dishId;
    public int ResturantId { get; } = resturantId;
}