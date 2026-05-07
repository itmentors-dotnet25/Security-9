using Application.Shared.Interfaces;
using Domain.Exceptions;
using MediatR;

namespace Application.Features.Commands.Auth.LoginUser;

/// <summary>
/// Обработчик входа: проверяет учётные данные и выдаёт JWT.
/// </summary>
public class LoginUserCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtService jwtService) : IRequestHandler<LoginUserCommand, LoginUserResult>
{
    public async Task<LoginUserResult> Handle(
        LoginUserCommand request, 
        CancellationToken cancellationToken)
    {
        // 🔍 Поиск по username ИЛИ email (поле Identifier)
        var user = await userRepository.GetByUsernameAsync(request.Identifier)
                   ?? await userRepository.GetByEmailAsync(request.Identifier);

        if (user == null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            // Бросаем доменное исключение для неверных кредов
            throw new InvalidCredentialsException(
                "Invalid username or password", 
                ErrorCodes.InvalidCredentials
            );
        }

        // 🎫 Генерация JWT
        return jwtService.GenerateToken(user);
    }
}
