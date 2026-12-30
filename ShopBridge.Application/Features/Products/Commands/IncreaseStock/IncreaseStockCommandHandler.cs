
using MediatR;
using ShopBridge.Application.Abstractions.Persistence;
using ShopBridge.Application.Abstractions.Repositories;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Domain.Entities;
using ShopBridge.Domain.Exceptions;

namespace ShopBridge.Application.Features.Products.Commands.IncreaseStock;

public class IncreaseStockCommandHandler(
    IProductRepository repo)
    : IRequestHandler<IncreaseStockCommand, ApiResponse<bool>>
{
    public async Task<ApiResponse<bool>> Handle(
        IncreaseStockCommand request, 
        CancellationToken cancellationToken)
    {
        var product = await repo.GetById(
            request.productId,
            cancellationToken);

        if (product is null)
        {
            BusinessException.Throw(
                611201816,
                "Product not found.",
                BusinessErrorType.NotFound);
        }

        await repo.IncreaseStockAsync(
            request.productId,
            request.quantity,
            cancellationToken);        

        return ApiResponse<bool>.SuccessResponse(true);
    }
}
