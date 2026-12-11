
using MediatR;
using ShopBridge.Application.Abstractions.Persistence;
using ShopBridge.Application.Abstractions.Repositories;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Domain.Entities;
using ShopBridge.Domain.Exceptions;

namespace ShopBridge.Application.Features.Categories.Commands.UpdateCategory;

public class UpdateCategoryCommandHandler(
    IGenericRepository<Category> repo,
    IUnitOfWork uow)
    : IRequestHandler<UpdateCategoryCommand, ApiResponse<Guid>>

{
    public async Task<ApiResponse<Guid>> Handle(
        UpdateCategoryCommand request, 
        CancellationToken cancellationToken)
    {
        var category = await repo.GetById(
            request.Id,
            cancellationToken);

        if (category is null)
        {
            BusinessException.Throw(
                612111801,
                "Category not found.",
                BusinessErrorType.NotFound);
        }

        if (request.ParentId.HasValue)
        {
            var parent = await repo.GetById(
                request.ParentId.Value,
                cancellationToken);

            if (parent is null)
            {
                BusinessException.Throw(
                    612111806,
                    "Parent category not found.",
                    BusinessErrorType.NotFound);
            }

            await EnsureNoCycle(
                category.Id,
                parent,
                cancellationToken);
        }

        var normalizedName = request.Name.Trim().ToLower();

        var isDuplicate = await repo.Any(
            x => x.Id != request.Id
                 && x.ParentId == request.ParentId
                 && x.Name.ToLower() == normalizedName,
            cancellationToken);

        if (isDuplicate)
        {
            BusinessException.Throw(
                612111816,
                "A category with this name already exists under the specified parent.",
                BusinessErrorType.Conflict);
        }

        category.UpdateInformation(
            request.Name,
            request.ParentId);

        await uow.SaveChangesAsync(cancellationToken);

        return ApiResponse<Guid>.SuccessResponse(category.Id);
    }

    private async Task EnsureNoCycle(
        Guid categoryId,
        Category newParent,
        CancellationToken cancellationToken)
    {
        var current = newParent;

        while (true)
        {
            if (current.Id == categoryId)
            {
                BusinessException.Throw(
                    612021901,
                    "The category hierarchy cannot contain a cycle.",
                    BusinessErrorType.Validation);
            }

            if (!current.ParentId.HasValue)
            {
                break;
            }

            var parent = await repo.GetById(
                current.ParentId.Value,
                cancellationToken);

            if (parent is null)
            {
                break;
            }

            current = parent;
        }
    }
}
