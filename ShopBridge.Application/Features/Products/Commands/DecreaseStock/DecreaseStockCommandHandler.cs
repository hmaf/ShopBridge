
using MediatR;
using ShopBridge.Application.Abstractions.Persistence;
using ShopBridge.Application.Abstractions.Repositories;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Domain.Entities;
using ShopBridge.Domain.Exceptions;

namespace ShopBridge.Application.Features.Products.Commands.DecreaseStock;

public class DecreaseStockCommandHandler(
    IGenericRepository<Product> repo,
    IUnitOfWork uow)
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

        product!.DecreaseStock(request.quantity);

        await uow.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.SuccessResponse(true);
    }
}
