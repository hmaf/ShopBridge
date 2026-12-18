
using Mapster;
using ShopBridge.Application.Common.Pagination;
using ShopBridge.Application.Features.Categories.Commands.CreateCategory;
using ShopBridge.Application.Features.Categories.DTOs;
using ShopBridge.Application.Features.Products.DTOs;
using ShopBridge.Domain.Entities;

namespace ShopBridge.Application.Common.Mapping;

public static class MappingConfig
{
    public static void RegisterMappings()
    {
        // Product
        TypeAdapterConfig<Product, ProductDto>.NewConfig();

        // Category
        TypeAdapterConfig<CreateCategoryCommand, Category>
            .NewConfig()
            .ConstructUsing(src => new Category(
                src.Name,
                src.ParentId));

        TypeAdapterConfig<Category, CategoryDto>.NewConfig();

        TypeAdapterConfig.GlobalSettings
            .NewConfig(typeof(PaginationResponse<>), typeof(PaginationResponse<>));
    }
}
