using System.Security.Claims;
using Application.Shared.DTOs.Users;

namespace Application.Shared.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static ShowUserDto ToUserProfile(this ClaimsPrincipal user) => 
        ShowUserDto.FromClaimsPrincipal(user);
}
