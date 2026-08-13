using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Resturants.Application.Dishes.Dtos;
using Resturants.Domain.Entities;
using Resturants.Domain.Exceptions;
using Resturants.Domain.Repositories;

namespace Resturants.Application.Dishes.Queries;

public class GetDishByIdQueryHandler:IRequestHandler<GetDishByIdQuery,DishDto>
{
    private readonly IDishesRepository _dishesRepository;
    private readonly IResturantsRepository _resturantsRepository;
    private readonly ILogger<GetDishByIdQueryHandler> _logger;
    private readonly IMapper _mapper;
    public GetDishByIdQueryHandler(IDishesRepository dishesRepository, IResturantsRepository resturantsRepository, ILogger<GetDishByIdQueryHandler> logger, IMapper mapper)
    {
        _dishesRepository=dishesRepository;
        _resturantsRepository=resturantsRepository;
        _logger=logger;
        _mapper=mapper;
    }
    public async Task<DishDto> Handle(GetDishByIdQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"Fetching dish by id {request.dishId}");

        var dishId=request.dishId;
        var resturantId=request.ResturantId;

        var resturant = await _resturantsRepository.GetByIdAsync(resturantId);
        if(resturant is null) throw new NotFoundException(nameof(Resturant),resturantId.ToString());

        if(resturant.Dishes.All(x => x.Id != dishId)) throw  new NotFoundException(nameof(Dish),dishId.ToString());

        var dishInResturant = resturant.Dishes.FirstOrDefault(x => x.Id==dishId);

        return dishInResturant is null ? throw new NotFoundException(nameof(Dish),dishId.ToString()) : _mapper.Map<DishDto>(dishInResturant);
    }
}