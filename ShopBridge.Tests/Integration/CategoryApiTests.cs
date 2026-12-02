
using Microsoft.Extensions.DependencyInjection;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Application.Features.Categories.DTOs;
using ShopBridge.Domain.Entities;
using ShopBridge.Infra.Persistence;
using ShopBridge.Tests.Integration.Infrastructure;
using System.Net.Http.Json;
using System.Net;
using Microsoft.EntityFrameworkCore;

namespace ShopBridge.Tests.Integration;

public class CategoryApiTests
    : IClassFixture<CustomWebApplicationFactory>

{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public CategoryApiTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetCategories_Should_Return_ActiveCategories()
    {
        // Arrange
        var category = new Category("Integration Test Category");
        var deletedCategory = new Category("Deleted Test Category");

        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            deletedCategory.SetDeleted(DateTime.Now, null);

            await dbContext.Categories.AddRangeAsync(
                category,
                deletedCategory);

            await dbContext.SaveChangesAsync();
        }

        try
        {
            // Act
            var response = await _client.GetAsync("/api/Category");

            var result = await response.Content
                .ReadFromJsonAsync<ApiResponse<List<CategoryDto>>>();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            Assert.NotNull(result);
            Assert.True(result.Success);
            Assert.NotNull(result.Data);

            Assert.Contains(result.Data, x => x.Id == category.Id);
            Assert.DoesNotContain(result.Data, x => x.Id == deletedCategory.Id);
        }
        finally
        {
            await CleanupCategories(category.Id, deletedCategory.Id);
        }
    }

    [Fact]
    public async Task GetCategoryById_Should_Return_Category_When_Exists()
    {
        // Arrange
        var category = new Category("Integration Test Category");

        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            await dbContext.Categories.AddAsync(category);
            await dbContext.SaveChangesAsync();
        }

        try
        {
            // Act
            var response = await _client.GetAsync(
                $"/api/Category/{category.Id}");

            var result = await response.Content
                .ReadFromJsonAsync<ApiResponse<CategoryDto>>();

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            Assert.NotNull(result);
            Assert.True(result.Success);
            Assert.NotNull(result.Data);

            Assert.Equal(category.Id, result.Data.Id);
            Assert.Equal("Integration Test Category", result.Data.Name);
            Assert.Null(result.Data.ParentId);
        }
        finally
        {
            await CleanupCategories(category.Id);
        }
    }

    [Fact]
    public async Task GetCategoryById_Should_Return_NotFound_When_Category_Does_Not_Exist()
    {
        // Arrange
        var categoryId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync(
            $"/api/Category/{categoryId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task CleanupCategories(params Guid[] categoryIds)
    {
        using var scope = _factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        await dbContext.Categories
            .IgnoreQueryFilters()
            .Where(x => categoryIds.Contains(x.Id))
            .ExecuteDeleteAsync();
    }
}
