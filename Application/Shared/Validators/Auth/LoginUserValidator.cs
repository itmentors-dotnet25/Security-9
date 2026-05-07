using Application.Shared.DTOs.Auth;
using FluentValidation;

namespace Application.Shared.Validators.Auth;

public class LoginUserCommandValidator : AbstractValidator<LoginUserDto>
{
    public LoginUserCommandValidator()
    {
        RuleFor(x => x.Identifier)
            .NotEmpty().WithMessage("Username or email is required")
            .MaximumLength(100);
            
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required");
    }
}
