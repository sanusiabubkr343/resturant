using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Resturants.Application.Resturants.Dtos;
using Resturants.Domain.Entities;
using Resturants.Domain.Repositories;

namespace Resturants.Application.Resturants.Commands.CreateResturant;

public class CreateResturantCommandHandler:IRequestHandler<CreateResturantCommand,int>
{

    private readonly IMapper _mapper;
    private readonly IResturantsRepository _resturantsRepository;
    private readonly ILogger<CreateResturantCommandHandler> _logger;
    public CreateResturantCommandHandler(ILogger<CreateResturantCommandHandler> logger, IResturantsRepository
        resturantsRepository, IMapper mapper)
    {
        _mapper=mapper;
        _resturantsRepository=resturantsRepository;
        _logger=logger;

    }
    public async Task<int> Handle(CreateResturantCommand request, CancellationToken cancellationToken)
    {

        _logger.LogInformation("Creating resturant with name {@resturant}",request);
        var resturant=_mapper.Map<Resturant>(request);
        return  await _resturantsRepository.CreateAsync(resturant);
    }
}