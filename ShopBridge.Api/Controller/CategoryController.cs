using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopBridge.Application.Common.Constants;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Application.Features.Categories.Commands.CreateCategory;
using ShopBridge.Application.Features.Categories.Commands.DeleteCategory;
using ShopBridge.Application.Features.Categories.Commands.UpdateCategory;
using ShopBridge.Application.Features.Categories.DTOs;
using ShopBridge.Application.Features.Categories.Queries.GetCategories;
using ShopBridge.Application.Features.Categories.Queries.GetCategoryById;
using System.Data;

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

    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ApiResponse<Guid>> Create(
        CreateCategoryCommand command,
        CancellationToken cancellationToken)
        => await _sender.Send(
            command,
            cancellationToken);

    [HttpPut("{id:guid}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ApiResponse<Guid>> Update(
        Guid id,
        [FromBody] UpdateCategoryCommand command,
        CancellationToken cancellationToken)
        => await _sender.Send(
            command with { Id = id },
            cancellationToken);

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ApiResponse<bool>> Delete(
        Guid id,
        CancellationToken cancellationToken)
        => await _sender.Send(
            new DeleteCategoryCommand(id),
            cancellationToken);
}
