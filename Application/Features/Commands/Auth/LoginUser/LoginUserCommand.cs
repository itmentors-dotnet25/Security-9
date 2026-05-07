using MediatR;

namespace Application.Features.Commands.Auth.LoginUser;

/// <summary>
/// Команда входа по логину/паролю с выдачей JWT.
/// </summary>
public record LoginUserCommand(string Identifier, string Password) 
    : IRequest<LoginUserResult>;
