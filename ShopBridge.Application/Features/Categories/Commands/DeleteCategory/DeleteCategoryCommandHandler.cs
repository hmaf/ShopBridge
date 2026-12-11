
using MediatR;
using ShopBridge.Application.Abstractions.Persistence;
using ShopBridge.Application.Abstractions.Repositories;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Domain.Entities;
using ShopBridge.Domain.Exceptions;

namespace ShopBridge.Application.Features.Categories.Commands.DeleteCategory;

public class DeleteCategoryCommandHandler(
    IGenericRepository<Category> repo,
    IUnitOfWork uow)
    : IRequestHandler<DeleteCategoryCommand, ApiResponse<bool>>
{
    public async Task<ApiResponse<bool>> Handle(
        DeleteCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var category = await repo.GetById(
            request.id,
            cancellationToken);

        if (category is null)
        {
            BusinessException.Throw(
                612111706,
                "Category not found.",
                BusinessErrorType.NotFound);
        }

        var hasActiveChildren = await repo.Any(
            x => x.ParentId == request.id,
            cancellationToken);

        if (hasActiveChildren)
        {
            BusinessException.Throw(
                612111716,
                "A category with active child categories cannot be deleted.",
                BusinessErrorType.Conflict);
        }

        repo.Delete(category);
        await uow.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.SuccessResponse(true);
    }
}
