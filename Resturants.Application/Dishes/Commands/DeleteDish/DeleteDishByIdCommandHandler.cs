using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Resturants.Domain.Entities;
using Resturants.Domain.Exceptions;
using Resturants.Domain.Repositories;

namespace Resturants.Application.Dishes.Commands.DeleteDish;

public class DeleteDishByIdCommandHandler:IRequestHandler<DeleteDishByIdCommand, Unit>
{
    private readonly IDishesRepository _dishesRepository;
    private readonly IResturantsRepository _resturantsRepository;
    private readonly ILogger<DeleteDishByIdCommandHandler> _logger;
    public DeleteDishByIdCommandHandler(IDishesRepository dishesRepository, IResturantsRepository resturantsRepository)
    {
        _dishesRepository=dishesRepository;
        _resturantsRepository=resturantsRepository;
    }


    public  async Task<Unit> Handle(DeleteDishByIdCommand request, CancellationToken cancellationToken)
    {
        var resturantId = request.resturantId;
        var resturant =  await  _resturantsRepository.GetByIdAsync(resturantId) ??
                         throw new NotFoundException(nameof(Resturant), resturantId.ToString());
        var dishesInResturant = resturant.Dishes;
        var dish = dishesInResturant.FirstOrDefault(x=>x.Id == request.dishId) ??
                   throw new NotFoundException(nameof(Dish), request.dishId.ToString());

        await _dishesRepository.DeleteDishAsync(dish);
        return Unit.Value;

    }
}