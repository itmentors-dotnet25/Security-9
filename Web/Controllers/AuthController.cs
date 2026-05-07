using Application.Features.Commands.Auth.LoginUser;
using Application.Features.Commands.Auth.RegisterUser;
using Application.Shared.DTOs.Auth;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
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
    
    /// <summary>
    /// Инициирует вход через Google (OAuth 2.0).
    /// Перенаправляет пользователя на страницу входа Google.
    /// </summary>
    [HttpGet("login-google")]
    [AllowAnonymous]
    public IActionResult LoginGoogle()
    {
        // Запускаем OAuth-поток со схемой "Google"
        // Фреймворк сам сгенерирует state, redirect_uri и уведёт пользователя на accounts.google.com
        return Challenge(
            new AuthenticationProperties 
            { 
                RedirectUri = "/api/auth/oauth-success" // Куда вернуться после обработки ответа от Google
            }, 
            GoogleDefaults.AuthenticationScheme);
    }
    
    /// <summary>
    /// Эндпоинт после успешного OAuth.
    /// Клиент получает токен из строки запроса и может сохранить его.
    /// В реальном приложении здесь можно отдать красивую страницу или редирект на фронтенд.
    /// </summary>
    [HttpGet("oauth-success")]
    [AllowAnonymous]
    public IActionResult OAuthSuccess([FromQuery] string token)
    {
        if (string.IsNullOrEmpty(token))
            return BadRequest(new { error = "Missing token" });

        // Возвращаем токен в формате, удобном для клиента
        // Клиент может прочитать это из fetch/axios ответа и сохранить в localStorage
        return Ok(new { access_token = token, token_type = "Bearer" });
    }
}
