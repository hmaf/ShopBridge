
using FluentValidation;

namespace ShopBridge.Application.Features.Products.Commands.IncreaseStock;

public class IncreaseStockCommandValidator
    : AbstractValidator<IncreaseStockCommand>
{
    public IncreaseStockCommandValidator()
    {
        RuleFor(o => o.productId)
            .NotEmpty();

        RuleFor(o => o.quantity)
            .GreaterThan(0);
    }
}
