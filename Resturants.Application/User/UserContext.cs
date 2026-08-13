using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace Resturants.Application.User;


public interface IUserContext
{
    CurrentUser? GetCurrentUser();
}



public partial class UserContext(IHttpContextAccessor httpContextAccessor):IUserContext
{
    public CurrentUser? GetCurrentUser()
    {
        var currentUser = httpContextAccessor.HttpContext?.User;
        if (currentUser == null)
        {
            throw new Exception("User context not  Found");
        }
        if (currentUser.Identity is not { IsAuthenticated: true })
        {
            return null;
        }
        var userId = currentUser.FindFirst(c=>c.Type == ClaimTypes.NameIdentifier)!.Value;
        var email = currentUser.FindFirst(c=>c.Type == ClaimTypes.Email)!.Value;
        var role = currentUser.Claims.Where(c=>c.Type == ClaimTypes.Role)!.Select(c=>c.Value);

        return new CurrentUser(userId, email, role);
    }
}

