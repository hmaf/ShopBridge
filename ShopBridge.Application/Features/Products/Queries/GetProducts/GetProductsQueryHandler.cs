
using Mapster;
using MediatR;
using ShopBridge.Application.Abstractions.Repositories;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Application.Common.Pagination;
using ShopBridge.Application.Features.Products.DTOs;
using ShopBridge.Domain.Entities;

namespace ShopBridge.Application.Features.Products.Queries.GetProducts;

public class GetProductsQueryHandler(
    IProductRepository productRepo)
    : IRequestHandler<GetProductsQuery, ApiResponse<PaginationResponse<ProductDto>>>
{
    public async Task<ApiResponse<PaginationResponse<ProductDto>>> Handle(
        GetProductsQuery request, 
        CancellationToken cancellationToken)
    {
        var products = productRepo.GetAllQuery();

        var pagedProducts = await productRepo.GetPaged(
            products,
            request.Pagination,
            cancellationToken);

        var response = pagedProducts.Adapt<PaginationResponse<ProductDto>>();

        return ApiResponse<PaginationResponse<ProductDto>>.SuccessResponse(response);
    }
}
