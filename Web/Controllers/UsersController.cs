using Application.Shared.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController() : ControllerBase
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
}
