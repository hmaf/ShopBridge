
using MediatR;
using ShopBridge.Application.Common.Mapping;

namespace ShopBridge.Application.Features.Products.Commands.DecreaseStock;

public record DecreaseStockCommand(
    Guid productId,
    int quantity)
    : IRequest<ApiResponse<bool>>;
