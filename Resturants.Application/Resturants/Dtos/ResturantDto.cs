using Resturants.Application.Dishes.Dtos;
using Resturants.Domain.Entities;

namespace Resturants.Application.Resturants.Dtos;

public class ResturantDto
{
    public int Id { get; set; }

    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string Category { get; set; }
    public bool HasDelivery { get; set; }

    public string? City { get; set; }
    public string? Street { get; set; }
    public string? PostalCode { get; set; }

    public List<DishDto> Dishes { get; set; } = [];


}

