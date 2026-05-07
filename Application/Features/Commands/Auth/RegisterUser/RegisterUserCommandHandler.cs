using Application.Shared.Interfaces;
using Domain.Entities;
using Domain.Exceptions;
using MediatR;

namespace Application.Features.Commands.Auth.RegisterUser;

/// <summary>
/// Обработчик команды регистрации.
/// Содержит бизнес-логику: проверка дубликатов, хеширование, сохранение.
/// </summary>
public class RegisterUserCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher) : IRequestHandler<RegisterUserCommand, RegisterUserResult>
{
    public async Task<RegisterUserResult> Handle(
        RegisterUserCommand request, 
        CancellationToken cancellationToken)
    {
        // Проверка на дубликаты (бросаем доменное исключение)
        var existingByUsername = await userRepository.GetByUsernameAsync(request.Username);
        var existingByEmail = await userRepository.GetByEmailAsync(request.Email);
        
        if (existingByUsername != null || existingByEmail != null)
        {
            throw new ConflictException(
                "Username or email already exists.",
                ErrorCodes.UserDuplicate,
                new { request.Username, request.Email }
            );
        }

        // Создание сущности
        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = passwordHasher.Hash(request.Password),
            RoleId = 1, // Default "User" (совпадает с сидом в миграции)
            CreatedAt = DateTime.UtcNow
        };

        await userRepository.AddAsync(user);

        return new RegisterUserResult(user.Id, user.Username, user.Email);
    }
}
