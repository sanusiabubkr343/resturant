using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Resturants.Application.Dishes.Dtos;
using Resturants.Domain.Entities;
using Resturants.Domain.Exceptions;
using Resturants.Domain.Repositories;

namespace Resturants.Application.Dishes.Commands.CreateDish;

public class CreateDishCommandHandler(ILogger<CreateDishCommandHandler> logger
    ,IResturantsRepository resturantsRepository,IDishesRepository dishesRepository,IMapper mapper):IRequestHandler<CreateDishCommand,DishDto>
{
    public async Task<DishDto> Handle(CreateDishCommand request, CancellationToken cancellationToken)
    {

        logger.LogInformation("Creating dish with name {@dish}",request);
        var _ = await resturantsRepository.GetByIdAsync(request.ResturantId) ??
                        throw new NotFoundException(nameof(Resturant),request.ResturantId.ToString());
        var dish = mapper.Map<Dish>(request);
        await dishesRepository.Create(dish);
        return mapper.Map<DishDto>(dish);
    }
}