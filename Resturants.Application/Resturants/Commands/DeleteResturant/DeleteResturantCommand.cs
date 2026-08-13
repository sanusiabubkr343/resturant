using MediatR;

namespace Resturants.Application.Resturants.Commands.DeleteResturant;

public record DeleteResturantCommand(int id) : IRequest;
