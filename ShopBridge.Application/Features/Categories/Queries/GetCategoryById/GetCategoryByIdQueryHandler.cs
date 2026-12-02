using Mapster;
using MediatR;
using ShopBridge.Application.Abstractions.Repositories;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Application.Features.Categories.DTOs;
using ShopBridge.Domain.Entities;
using ShopBridge.Domain.Exceptions;

namespace ShopBridge.Application.Features.Categories.Queries.GetCategoryById;

public class GetCategoryByIdQueryHandler(
    IGenericRepository<Category> repo)
    : IRequestHandler<GetCategoryByIdQuery, ApiResponse<CategoryDto>>
{
    public async Task<ApiResponse<CategoryDto>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var category = await repo.GetById(
            request.Id,
            cancellationToken);

        if (category is null)
        {
            BusinessException.Throw(
                612021813,
                "Category not found.",
                BusinessErrorType.NotFound);
        }

        var result = category.Adapt<CategoryDto>();

        return ApiResponse<CategoryDto>.SuccessResponse(result);
    }
}
