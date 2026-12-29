
using FluentValidation;

namespace ShopBridge.Application.Features.Authentication.Commands.Logout;

public class LogoutCommandValidator
    : AbstractValidator<LogoutCommand>
{
    public LogoutCommandValidator()
    {
        RuleFor(o => o.refreshToken)
            .NotEmpty();
    }
}
