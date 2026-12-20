
using FluentValidation;

namespace ShopBridge.Application.Features.Products.Commands.DecreaseStock;

public class DecreaseStockCommandValidator
    : AbstractValidator<DecreaseStockCommand>
{
    public DecreaseStockCommandValidator()
    {
        RuleFor(o => o.productId)
            .NotEmpty();

        RuleFor(o => o.quantity)
            .GreaterThan(0);
    }
}
