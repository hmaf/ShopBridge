using MediatR;
using ShopBridge.Application.Abstractions.Persistence;
using ShopBridge.Application.Abstractions.Repositories;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Domain.Entities;
using ShopBridge.Domain.Exceptions;

namespace ShopBridge.Application.Features.Products.Commands.UpdateProduct;

public class UpdateProductCommandHandler(
    IGenericRepository<Product> productRepo,
    IGenericRepository<Category> categoryRepo,
    IUnitOfWork uow)
    : IRequestHandler<UpdateProductCommand, ApiResponse<Guid>>
{
    public async Task<ApiResponse<Guid>> Handle(
        UpdateProductCommand request, 
        CancellationToken cancellationToken)
    {
        var product = await productRepo.GetById(
            request.id,
            cancellationToken);

        if (product is null)
        {
            BusinessException.Throw(
                611241429,
                $"Product with ID '{request.id}' was not found.",
                BusinessErrorType.NotFound);
        }

        var categoryExists = await categoryRepo.Any(
            x => x.Id == request.categoryId,
            cancellationToken);

        if (!categoryExists)
        {
            BusinessException.Throw(
                611151448,
                "Category not found.",
                BusinessErrorType.NotFound);
        }

        product.UpdateInformation(
            request.name,
            request.price,
            request.stock,
            request.categoryId);

        await uow.SaveChangesAsync(cancellationToken);

        return ApiResponse<Guid>.SuccessResponse(product.Id);
    }
}
