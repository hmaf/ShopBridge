using MediatR;
using ShopBridge.Application.Common.Mapping;

namespace ShopBridge.Application.Features.Categories.Commands.CreateCategory;

public record CreateCategoryCommand(
    string Name,
    Guid? ParentId
) : IRequest<ApiResponse<Guid>>;
