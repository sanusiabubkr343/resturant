using MediatR;
using Microsoft.Extensions.Logging;
using Resturants.Domain.Entities;
using Resturants.Domain.Exceptions;
using Resturants.Domain.Repositories;

namespace Resturants.Application.Resturants.Commands.DeleteResturant;

public class DeleteResturantCommandHandler : IRequestHandler<DeleteResturantCommand>
{

    private readonly IResturantsRepository _resturantsRepository;
    private readonly ILogger<DeleteResturantCommandHandler> _logger;
    public DeleteResturantCommandHandler(ILogger<DeleteResturantCommandHandler> logger, IResturantsRepository resturantsRepository)
    {
        _resturantsRepository = resturantsRepository;
        _logger = logger;
    }
    public async Task Handle(DeleteResturantCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deleting resturant with id {id}", request.id);

        var restuarnt = await _resturantsRepository.GetByIdAsync(request.id)
            ?? throw new NotFoundException("Resturant",request.id.ToString());

        await _resturantsRepository.DeleteResturantAsync(restuarnt);
    }
}