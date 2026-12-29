
using FluentValidation;

namespace ShopBridge.Application.Features.Authentication.Commands.Refresh;

public class RefreshTokenCommandValidator
    : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(o => o.refreshToken)
            .NotEmpty();
    }
}
