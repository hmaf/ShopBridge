
using MediatR;
using ShopBridge.Application.Common.Mapping;

namespace ShopBridge.Application.Features.Categories.Commands.DeleteCategory;

public record DeleteCategoryCommand(Guid id)
    : IRequest<ApiResponse<bool>>;
