
using MediatR;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Application.Features.Categories.DTOs;

namespace ShopBridge.Application.Features.Categories.Queries.GetCategoryById;

public record GetCategoryByIdQuery(Guid Id) 
    : IRequest<ApiResponse<CategoryDto>>;
