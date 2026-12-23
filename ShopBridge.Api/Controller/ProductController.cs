using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopBridge.Application.Common.Constants;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Application.Common.Pagination;
using ShopBridge.Application.Features.Products.Commands.CreateProduct;
using ShopBridge.Application.Features.Products.Commands.DecreaseStock;
using ShopBridge.Application.Features.Products.Commands.DeleteProduct;
using ShopBridge.Application.Features.Products.Commands.IncreaseStock;
using ShopBridge.Application.Features.Products.Commands.UpdateProduct;
using ShopBridge.Application.Features.Products.DTOs;
using ShopBridge.Application.Features.Products.Queries.GetProductById;
using ShopBridge.Application.Features.Products.Queries.GetProducts;
using System.Data;
using System.Diagnostics;

namespace ShopBridge.Api.Controller;

[ApiController]
[Route("api/Product")]
public class ProductController : BaseController
{
    public ProductController(ISender sender) : base(sender)
    {
    }

    [HttpGet]
    public async Task<ApiResponse<PaginationResponse<ProductDto>>> GetAll(
        int pageNumber = 1,
        int pageSize = 10,
        Guid? categoryId = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        string? searchTerm = null,
        CancellationToken cancellationToken = default)
        => await _sender.Send(
            new GetProductsQuery(
                pageNumber,
                pageSize,
                categoryId,
                minPrice,
                maxPrice,
                searchTerm),
            cancellationToken);

    [HttpGet("{id:guid}")]
    public async Task<ApiResponse<ProductDto?>> GetById(
        Guid id,
        CancellationToken cancellationToken)
        => await _sender.Send(
               new GetProductByIdQuery(id),
               cancellationToken);

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost]
    public async Task<ApiResponse<Guid>> Create(
        CreateProductCommand command,
        CancellationToken cancellationToken)
        => await _sender.Send(command, cancellationToken);

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPut("{id:guid}")]
    public async Task<ApiResponse<Guid>> Update(
        Guid id,
        [FromBody] UpdateProductCommand command,
        CancellationToken cancellationToken)
        => await _sender.Send(
               command with { id = id },
               cancellationToken);

    [Authorize(Roles = RoleNames.Admin)]
    [HttpDelete("{id:guid}")]
    public async Task<ApiResponse<bool>> Delete(
        Guid id,
        CancellationToken cancellationToken)
        => await _sender.Send(
               new DeleteProductCommand(id),
               cancellationToken);

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPatch("{id:guid}/increase-stock")]
    public async Task<ApiResponse<bool>> IncreaseStock(
        Guid id,
        int quantity,
        CancellationToken cancellationToken)
        => await _sender.Send(
            new IncreaseStockCommand(id, quantity),
            cancellationToken);

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPatch("{id:guid}/decrease-stock")]
    public async Task<ApiResponse<bool>> DecreaseStock(
        Guid id,
        int quantity,
        CancellationToken cancellationToken)
        => await _sender.Send(
            new DecreaseStockCommand(id, quantity),
            cancellationToken);
}
