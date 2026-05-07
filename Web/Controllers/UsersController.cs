using Application.Shared.DTOs.Users;
using Application.Shared.Extensions;
using Application.Shared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IUserRepository userRepository) : ControllerBase
{
    /// <summary>
    /// Профиль текущего пользователя.
    /// Доступен ТОЛЬКО через "Basic" аутентификацию.
    /// </summary>
    [HttpGet("me")]
    [Authorize(AuthenticationSchemes = "Basic")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetMe() => Ok(User.ToUserProfile());
    
    /// <summary>
    /// Список всех пользователей.
    /// Доступен ТОЛЬКО администраторам через JWT
    /// </summary>
    [HttpGet]
    [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll()
    {
        var users = await userRepository.GetAllAsync();
        
        return Ok(users.Select(ShowUserDto.FromEntity));
    }
}
