
using MediatR;
using ShopBridge.Application.Abstractions.Persistence;
using ShopBridge.Application.Abstractions.Repositories;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Domain.Entities;
using ShopBridge.Domain.Exceptions;

namespace ShopBridge.Application.Features.Products.Commands.CreateProduct;

public class CreateProductCommandHandler(
    IGenericRepository<Category> categoryRepo, 
    IGenericRepository<Product> ProductRepo, 
    IUnitOfWork uow) 
    : IRequestHandler<CreateProductCommand, ApiResponse<Guid>>
{

    public async Task<ApiResponse<Guid>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var categoryExists = await categoryRepo.Any(
            x => x.Id == request.CategoryId,
            cancellationToken);

        if (!categoryExists)
        {
            BusinessException.Throw(
                611151442,
                "Category not found.",
                BusinessErrorType.NotFound);
        }

        var product = new Product(request.Name,
            request.Price,
            request.Stock,
            request.CategoryId);

        await ProductRepo.Add(product, cancellationToken);

        await uow.SaveChangesAsync(cancellationToken);

        return ApiResponse<Guid>.SuccessResponse(product.Id);
    }
}
