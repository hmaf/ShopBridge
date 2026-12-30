
using MediatR;
using ShopBridge.Application.Abstractions.Persistence;
using ShopBridge.Application.Abstractions.Repositories;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Domain.Entities;
using ShopBridge.Domain.Exceptions;

namespace ShopBridge.Application.Features.Products.Commands.DecreaseStock;

public class DecreaseStockCommandHandler(
    IProductRepository repo)
    : IRequestHandler<DecreaseStockCommand, ApiResponse<bool>>
{
    public async Task<ApiResponse<bool>> Handle(
        DecreaseStockCommand request, 
        CancellationToken cancellationToken)
    {
        var product = await repo.GetById(
            request.productId,
            cancellationToken); 

        if (product is null)
        {
            BusinessException.Throw(
                611201822,
                "Product not found.",
                BusinessErrorType.NotFound);
        }

        var affectedRows = await repo.DecreaseStockAsync(
            request.productId,
            request.quantity,
            cancellationToken);

        if (affectedRows == 0)
        {
            BusinessException.Throw(
                612301558,
                "Insufficient product stock.",
                BusinessErrorType.Validation);
        }

        return ApiResponse<bool>.SuccessResponse(true);
    }
}
