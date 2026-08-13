using Resturants.Domain.Entities;

namespace Resturants.Application.Dishes.Dtos;

public  class DishDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }

    public int? KiloCalories { get; set; }

    public int ResturantId { get; set; }


    public static DishDto FromEntity(Dish dish)
    {
        return new DishDto()
        {
            Id = dish.Id,
            Name = dish.Name,
            Description = dish.Description,
            Price = dish.Price,
            KiloCalories = dish.KiloCalories,
            ResturantId = dish.ResturantId
        };
    }
}