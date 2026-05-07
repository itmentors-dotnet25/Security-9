using Application.Features.Commands.Auth.RegisterUser;

namespace Application.Shared.DTOs.Auth;

public record RegisterUserDto(string Username, string Email, string Password)
{
    public RegisterUserCommand ToCommand() => 
        new(Username, Email, Password);   
}
