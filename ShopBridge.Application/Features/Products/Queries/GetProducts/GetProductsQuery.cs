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
    public GetProductsQuery(int PageSize, int PageNumber)
    {
        Pagination = new PaginationRequest(PageSize, PageNumber);
    }
}
