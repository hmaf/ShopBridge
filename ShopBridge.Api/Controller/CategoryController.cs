using MediatR;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Application.Features.Categories.DTOs;
using ShopBridge.Application.Features.Categories.Queries.GetCategories;
using ShopBridge.Application.Features.Categories.Queries.GetCategoryById;

namespace ShopBridge.Api.Controller;

[Route("api/[controller]")]
[ApiController]
public class CategoryController : BaseController
{
    public CategoryController(ISender sender) : base(sender)
    {
    }

    [HttpGet]
    public async Task<ApiResponse<List<CategoryDto>>> GetCategories(
        CancellationToken cancellationToken)
        => await _sender.Send(
            new GetCategoriesQuery(),
            cancellationToken);

    [HttpGet("{id:guid}")]
    public async Task<ApiResponse<CategoryDto>> GetCategoryById(
        Guid id,
        CancellationToken cancellationToken) 
        => await _sender.Send(
            new GetCategoryByIdQuery(id),
            cancellationToken);
}
