using Application.Features.Commands.Auth;
using Application.Shared.DTOs.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

/// <summary>
/// Тонкий контроллер: только приём DTO, отправка команды и возврат результата.
/// Вся бизнес-логика и валидация находятся в Application.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController(ISender sender) : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType(typeof(RegisterUserResult), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterUserDto dto, 
        CancellationToken ct)
    {
        var result = await sender.Send(dto.ToCommand(), ct);
        
        return CreatedAtAction(nameof(Register), new { id = result.Id }, result);
    }
    
    /// <summary>
    /// Проверка учётных данных через заголовок Authorization: Basic ...
    /// Тело запроса не используется. При успехе возвращает 200.
    /// </summary>
    [HttpPost("login-basic")]
    [AllowAnonymous] // Разрешаем всем. Проверка в контроллере.
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult LoginBasic()
    {
        // Если мы здесь, значит аутентификация прошла, но не известно успешно или нет (если заголовок неверный)
        // В методе /api/users/me используется не [AllowAnonymous] а [Authorize(AuthenticationSchemes = "Basic")]
        // Здесь альтернативный (менее удобный) подход в проверке Аутентификации.
        
        // Проверяем, что пользователь аутентифицирован
        return (User.Identity?.IsAuthenticated == true)
            ? Ok(new { message = "Basic authentication successful", username = User.Identity.Name })
            : Unauthorized(new { message = "Invalid or missing Authorization header" });
    }
    
    /// <summary>
    /// Вход по логину/email и паролю с выдачей JWT.
    /// </summary>
    [HttpPost("login-jwt")]
    [AllowAnonymous] // ← Анонимный, проверка кредов внутри хендлера
    [ProducesResponseType(typeof(LoginUserResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> LoginJwt(
        [FromBody] LoginUserDto dto, 
        CancellationToken ct)
    {
        var result = await sender.Send(dto.ToCommand(), ct);
        return Ok(result);
    }
}
