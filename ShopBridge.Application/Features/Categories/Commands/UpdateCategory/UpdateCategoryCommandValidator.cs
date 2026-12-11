
using FluentValidation;

namespace ShopBridge.Application.Features.Categories.Commands.UpdateCategory;

public class UpdateCategoryCommandValidator
    : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(o => o.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(name =>
                name.Trim().Length >= 2 &&
                name.Trim().Length <= 200);
    }

}
