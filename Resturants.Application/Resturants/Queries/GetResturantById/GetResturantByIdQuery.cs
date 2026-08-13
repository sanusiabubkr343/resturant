using MediatR;
using Resturants.Application.Resturants.Dtos;

namespace Resturants.Application.Resturants.Queries.GetResturantById;
public record GetResturantByIdQuery(int Id)
    : IRequest<ResturantDto>;