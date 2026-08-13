using AutoMapper;
using Resturants.Application.Dishes.Commands.CreateDish;
using Resturants.Domain.Entities;

namespace Resturants.Application.Dishes.Dtos;

public class DishesProfile:Profile
{
    public  DishesProfile()
    {  CreateMap<CreateDishCommand, Dish>();
        CreateMap<Dish, DishDto>();
    }
}