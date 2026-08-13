using MediatR;
using Microsoft.Extensions.Options;
using Resturants.Domain.Entities;

namespace Resturants.Application.Resturants.Commands.UpdateResturant;

public class UpdateResturantCommand : IRequest
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public bool? HasDelivery { get; set; }
}

