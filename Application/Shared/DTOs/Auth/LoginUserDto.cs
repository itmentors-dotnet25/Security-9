using Application.Features.Commands.Auth.LoginUser;

namespace Application.Shared.DTOs.Auth;

/// <summary>
/// DTO для входа через логин/пароль (входной контракт от клиента).
/// Знает, как преобразовать себя в бизнес-команду.
/// </summary>
public record LoginUserDto(string Identifier, string Password)
{
    public LoginUserCommand ToCommand() => 
        new(Identifier, Password);
}
