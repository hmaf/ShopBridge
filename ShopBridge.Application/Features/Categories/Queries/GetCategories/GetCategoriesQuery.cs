
using MediatR;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Application.Features.Categories.DTOs;

namespace ShopBridge.Application.Features.Categories.Queries.GetCategories;

public record GetCategoriesQuery
    : IRequest<ApiResponse<List<CategoryDto>>>;
