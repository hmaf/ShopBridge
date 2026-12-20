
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

        #region filtering
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            products = products.Where(
                p => p.Name.Contains(request.SearchTerm));

        if (request.CategoryId.HasValue)
            products = products.Where(o => o.CategoryId == request.CategoryId.Value);

        if (request.MinPrice.HasValue)
            products = products.Where(o => o.Price >= request.MinPrice.Value);

        if (request.MaxPrice.HasValue)
            products = products.Where(o => o.Price <= request.MaxPrice.Value);
        #endregion

        #region sorting
        products = products
            .OrderByDescending(p => p.CDate)
            .ThenByDescending(p => p.Id);
        #endregion

        #region pagination
        var pagedProducts = await productRepo.GetPaged(
            products,
            request.Pagination,
            cancellationToken);
        #endregion

        var response = pagedProducts.Adapt<PaginationResponse<ProductDto>>();

        return ApiResponse<PaginationResponse<ProductDto>>.SuccessResponse(response);
    }
}
