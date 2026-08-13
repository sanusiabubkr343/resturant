using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Resturants.Application.Dishes.Dtos;
using Resturants.Domain.Entities;
using Resturants.Domain.Exceptions;
using Resturants.Domain.Repositories;

namespace Resturants.Application.Dishes.Queries;

public class GetAlllDishesQueryHandler:IRequestHandler<GetAlllDishesQuery,IEnumerable<DishDto>>
{
    private readonly ILogger<GetAlllDishesQueryHandler> _logger;
    private readonly IResturantsRepository _resturantsRepository;
    private readonly IMapper _mapper;
    public GetAlllDishesQueryHandler(ILogger<GetAlllDishesQueryHandler> logger,
        IResturantsRepository resturantsRepository, IMapper mapper)
    {
        _logger = logger;
        _resturantsRepository = resturantsRepository;
        _mapper = mapper;
    }
    public async Task<IEnumerable<DishDto>> Handle(GetAlllDishesQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Retrieving all dishes for restaurant with id: {RestaurantId}", request.ResturantId);
        var resturantId = request.ResturantId;
        var resturant = await _resturantsRepository.GetByIdAsync(resturantId);
        if(resturant is null ) throw new NotFoundException(nameof(Resturant),resturantId.ToString());
        var result = _mapper.Map<IEnumerable<DishDto>>(resturant.Dishes);
        return result;
    }

}