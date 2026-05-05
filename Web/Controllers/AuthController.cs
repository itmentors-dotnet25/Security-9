using Application.Features.Commands.Auth;
using Application.Shared.DTOs.Auth;
using MediatR;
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
}
