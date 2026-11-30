using MediatR;
using ShopBridge.Application.Abstractions.Persistence;
using ShopBridge.Application.Abstractions.Repositories;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Domain.Entities;
using ShopBridge.Domain.Exceptions;

namespace ShopBridge.Application.Features.Products.Commands.DeleteProduct;

public class DeleteProductCommandHandler(
    IGenericRepository<Product> repo,
    IUnitOfWork uow)
    : IRequestHandler<DeleteProductCommand, ApiResponse<bool>>
{


    public async Task<ApiResponse<bool>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await repo.GetById(
            request.Id,
            cancellationToken);

        if (product is null)
        {
            BusinessException.Throw(
                611301625,
                "Product not found.",
                BusinessErrorType.NotFound);
        }

        repo.Delete(product);
        await uow.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.SuccessResponse(true);
    }
}
