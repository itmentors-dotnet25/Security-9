using Application.Shared.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Commands.Auth.SignInWithGoogle;

/// <summary>
/// Обработчик команды входа через Google.
/// Реализует бизнес-логику: поиск/создание пользователя, привязка аккаунта, генерация токена.
/// </summary>
public class SignInWithGoogleHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtService jwtService,
    ILogger<SignInWithGoogleHandler> logger)
    : IRequestHandler<SignInWithGoogleCommand, SignInWithGoogleResult>
{
    public async Task<SignInWithGoogleResult> Handle(
        SignInWithGoogleCommand command, 
        CancellationToken ct)
    {
        try
        {
            // 1. Поиск пользователя по ExternalId или Email
            var user = await userRepository.GetByExternalIdAsync(command.ExternalId)
                ?? await userRepository.GetByEmailAsync(command.Email);

            if (user == null)
            {
                // 2. Регистрация нового пользователя
                user = new User
                {
                    Username = command.Name ?? command.Email.Split('@')[0],
                    Email = command.Email,
                    // Случайный пароль — вход только через провайдера
                    PasswordHash = passwordHasher.Hash(Guid.NewGuid().ToString()),
                    ExternalId = command.ExternalId,
                    RoleId = 1, // Default "User"
                    CreatedAt = DateTime.UtcNow
                };
                
                await userRepository.AddAsync(user);
                
                // Перечитываем пользователя после сохранения (для получения Id и других полей)
                user = await userRepository.GetByExternalIdAsync(command.ExternalId);
            }
            else if (string.IsNullOrEmpty(user.ExternalId))
            {
                // 3. Привязка Google-аккаунта к существующему пользователю
                user.ExternalId = command.ExternalId;
                await userRepository.UpdateAsync(user);
            }

            if (user == null)
            {
                logger.LogError(
                    "[{CorrelationId}] Failed to retrieve user after creation. ExternalId: {ExternalId}", 
                    command.CorrelationId, command.ExternalId);
                
                return new SignInWithGoogleResult(
                    false, null, "USER_NOT_FOUND", "Failed to retrieve user after creation");
            }

            // 4. Генерация JWT-токена
            var tokenResult = jwtService.GenerateToken(user);
            
            logger.LogInformation(
                "[{CorrelationId}] Google sign-in successful for user {Email} (Id: {UserId})", 
                command.CorrelationId, command.Email, user.Id);
            
            return new SignInWithGoogleResult(
                true, tokenResult.AccessToken, null, null);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, 
                "[{CorrelationId}] Error during Google sign-in for {Email}", 
                command.CorrelationId, command.Email);
            
            return new SignInWithGoogleResult(
                false, null, "INTERNAL_ERROR", ex.Message);
        }
    }
}
