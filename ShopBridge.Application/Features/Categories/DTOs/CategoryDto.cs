
namespace ShopBridge.Application.Features.Categories.DTOs;

public record CategoryDto(
    Guid Id,
    string Name,
    Guid? ParentId);
