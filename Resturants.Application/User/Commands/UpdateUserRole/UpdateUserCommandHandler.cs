using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Resturants.Domain.Exceptions;

namespace Resturants.Application.User.Commands;

public class UpdateUserCommandHandler:IRequestHandler<UpdateUserCommand>
{
    private readonly ILogger<UpdateUserCommandHandler> _logger;
    private readonly IMapper _mapper;
    private readonly IUserContext _userContext;
    private readonly IUserStore<Domain.Entities.User> _userStore;

    public UpdateUserCommandHandler(ILogger<UpdateUserCommandHandler> logger, IMapper mapper, IUserContext userContext
    , IUserStore<Domain.Entities.User> userStore)
    {
        _logger = logger;
        _mapper = mapper;
        _userContext = userContext;
        _userStore = userStore;
    }

    public  async Task Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var authUser = _userContext.GetCurrentUser();
        _logger.LogInformation("Updating user with id: {UserId}", authUser!.Id);

        var dbUser = await _userStore.FindByIdAsync(authUser.Id, cancellationToken);
        if (dbUser == null)
        {
            throw new NotFoundException("User", authUser!.Id.ToString());
        }
        dbUser.DateOfBirth = request.DateOfBirth;
        dbUser.Nationality = request.Nationality;
        await _userStore.UpdateAsync(dbUser, cancellationToken);

    }
}