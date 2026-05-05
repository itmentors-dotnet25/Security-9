using Application.Shared.DTOs.Auth;
using FluentValidation;

namespace Application.Shared.Validators.Auth;

public class LoginUserValidator : AbstractValidator<LoginUserDto>
{
    public LoginUserValidator()
    {
        RuleFor(x => x.Username).NotEmpty();
        RuleFor(x => x.Password).NotEmpty();
    }
}
