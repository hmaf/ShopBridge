using Mapster;
using MediatR;
using ShopBridge.Application.Abstractions.Repositories;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Application.Features.Categories.DTOs;
using ShopBridge.Domain.Entities;
using System.Security.AccessControl;

namespace ShopBridge.Application.Features.Categories.Queries.GetCategories;

public class GetCategoriesQueryHandler(
    IGenericRepository<Category> repo)
    : IRequestHandler<GetCategoriesQuery, ApiResponse<List<CategoryDto>>>
{
    public async Task<ApiResponse<List<CategoryDto>>> Handle(
        GetCategoriesQuery request, 
        CancellationToken cancellationToken)
    {
        var categories = await repo.GetAll(cancellationToken);

        var result = categories.Adapt<List<CategoryDto>>();

        return ApiResponse<List<CategoryDto>>.SuccessResponse(result);
    }
}
