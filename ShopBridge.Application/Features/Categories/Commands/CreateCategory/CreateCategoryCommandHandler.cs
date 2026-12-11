
using Mapster;
using MediatR;
using ShopBridge.Application.Abstractions.Persistence;
using ShopBridge.Application.Abstractions.Repositories;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Domain.Entities;
using ShopBridge.Domain.Exceptions;

namespace ShopBridge.Application.Features.Categories.Commands.CreateCategory;

public class CreateCategoryCommandHandler(
    IGenericRepository<Category> repo,
    IUnitOfWork uow)
    : IRequestHandler<CreateCategoryCommand, ApiResponse<Guid>>
{
    public async Task<ApiResponse<Guid>> Handle(
        CreateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var normalizedName = request.Name.Trim().ToLower();

        if (request.ParentId.HasValue)
        {
            var parent = await repo.GetById(
                request.ParentId.Value,
                cancellationToken);

            if (parent is null)
            {
                BusinessException.Throw(
                    612021617,
                    "Parent category not found.",
                    BusinessErrorType.NotFound);
            }
        }

        var isDuplicate = await repo.Any(
            x => x.ParentId == request.ParentId
                && x.Name.ToLower() == normalizedName,
            cancellationToken);

        if (isDuplicate)
        {
            BusinessException.Throw(
                612021742,
                "A category with this name already exists under the specified parent.",
                BusinessErrorType.Conflict);
        }


        var category = request.Adapt<Category>();

        await repo.Add(category, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);

        return ApiResponse<Guid>.SuccessResponse(category.Id);
    }
}
