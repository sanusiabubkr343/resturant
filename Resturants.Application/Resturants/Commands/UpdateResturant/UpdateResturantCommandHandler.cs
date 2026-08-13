using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Resturants.Domain.Entities;
using Resturants.Domain.Exceptions;
using Resturants.Domain.Repositories;

namespace Resturants.Application.Resturants.Commands.UpdateResturant;

public class UpdateResturantCommandHandler: IRequestHandler<UpdateResturantCommand>
{
    private readonly IResturantsRepository _resturantsRepository;
    private readonly ILogger<UpdateResturantCommandHandler> _logger;
    private readonly IMapper _mapper;

    public UpdateResturantCommandHandler(IResturantsRepository resturantsRepository,
        ILogger<UpdateResturantCommandHandler> logger,
        IMapper mapper)
    {
        _resturantsRepository=resturantsRepository;
        _logger = logger;
        _mapper=mapper;
    }
    public async Task Handle(UpdateResturantCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Updating resturant with id {id}", request.Id);
        var resturant =await _resturantsRepository.GetByIdAsync(request.Id)
                       ?? throw new NotFoundException("Resturant",request.Id.ToString());

        _mapper.Map(request, resturant);

        _logger.LogInformation("{@Restaurant}", resturant);

        await _resturantsRepository.SaveChanges(resturant);

    }
}