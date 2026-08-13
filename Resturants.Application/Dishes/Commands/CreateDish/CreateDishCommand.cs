using System.Text.Json.Serialization;
using MediatR;
using Resturants.Application.Dishes.Dtos;

namespace Resturants.Application.Dishes.Commands.CreateDish;

public class CreateDishCommand : IRequest<DishDto>
{
    public required string Name { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
    public int? KiloCalories { get; set; }
    [JsonIgnore] public int ResturantId { get; set; }


}