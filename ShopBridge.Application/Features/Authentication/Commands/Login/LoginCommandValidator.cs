
using FluentValidation;

namespace ShopBridge.Application.Features.Authentication.Commands.Login;

public class LoginCommandValidator
    : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(x => x.password)
            .NotEmpty();
    }
}
