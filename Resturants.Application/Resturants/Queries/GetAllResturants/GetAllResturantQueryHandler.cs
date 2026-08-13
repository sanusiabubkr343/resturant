using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Resturants.Application.Resturants.Dtos;
using Resturants.Domain.Repositories;

namespace Resturants.Application.Resturants.Queries.GetAllResturants;

public class GetAllResturantQueryHandler:IRequestHandler<GetAllResturantQuery, IEnumerable<ResturantDto>>
{

    private readonly IResturantsRepository _resturantsRepository;
    private readonly ILogger<GetAllResturantQueryHandler> _logger;
    private readonly IMapper _mapper;

    public GetAllResturantQueryHandler(
        IResturantsRepository resturantsRepository,
        ILogger<GetAllResturantQueryHandler> logger,
        IMapper mapper)
    {
        _resturantsRepository = resturantsRepository;
        _logger = logger;
        _mapper=mapper;

    }


    public async Task<IEnumerable<ResturantDto>> Handle(GetAllResturantQuery request, CancellationToken cancellationToken)
    {  _logger.LogInformation("Fetching all restaurants.");
        var resturants = await _resturantsRepository.GetAllAsync();
        var restuarantDto = _mapper.Map<IEnumerable<ResturantDto?>>(resturants);


        return restuarantDto!;

    }
}