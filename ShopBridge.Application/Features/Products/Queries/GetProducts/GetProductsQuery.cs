using MediatR;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Application.Common.Pagination;
using ShopBridge.Application.Features.Products.DTOs;
using System.Text.Json.Serialization;

namespace ShopBridge.Application.Features.Products.Queries.GetProducts;

public class GetProductsQuery
    : IRequest<ApiResponse<PaginationResponse<ProductDto>>>
{
    public PaginationRequest Pagination { get; }
    public Guid? CategoryId { get; }
    public decimal? MinPrice { get; }
    public decimal? MaxPrice { get; }
    public string? SearchTerm { get; }

    public GetProductsQuery(
        int pageNumber,
        int pageSize,
        Guid? categoryId = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        string? searchTerm = null)
    {
        Pagination = new PaginationRequest(pageSize, pageNumber);
        CategoryId = categoryId;
        MinPrice = minPrice;
        MaxPrice = maxPrice;
        SearchTerm = searchTerm;
    }
}
