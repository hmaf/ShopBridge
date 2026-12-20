
using MediatR;
using ShopBridge.Application.Common.Mapping;

namespace ShopBridge.Application.Features.Products.Commands.IncreaseStock;

public record IncreaseStockCommand(
    Guid productId,
    int quantity)
    : IRequest<ApiResponse<bool>>;
