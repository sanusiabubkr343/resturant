using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Resturants.Application.Resturants.Dtos;
using Resturants.Domain.Exceptions;
using Resturants.Domain.Repositories;

namespace Resturants.Application.Resturants.Queries.GetResturantById;

public class GetResturantByIdQueryHandler:IRequestHandler<GetResturantByIdQuery,ResturantDto>
{
    private readonly IResturantsRepository _resturantsRepository;
    private readonly ILogger<GetResturantByIdQueryHandler> _logger;
    private readonly IMapper _mapper;

    public GetResturantByIdQueryHandler(
        IResturantsRepository resturantsRepository,
        ILogger<GetResturantByIdQueryHandler> logger,
        IMapper mapper)

    {
        _resturantsRepository = resturantsRepository;
        _logger = logger;
        _mapper=mapper;
    }

    public async Task<ResturantDto> Handle(GetResturantByIdQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"Fetching resturant by id {request.Id}");
        var resturant =  await _resturantsRepository.GetByIdAsync(request.Id)
                         ?? throw new NotFoundException("Resturant",request.Id.ToString());

        _logger.LogInformation($"Fetching resturant by id {request.Id}");

        return resturant is null ? null : _mapper.Map<ResturantDto>(resturant);
    }


}