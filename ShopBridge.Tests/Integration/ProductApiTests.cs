
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Application.Common.Pagination;
using ShopBridge.Application.Features.Products.DTOs;
using ShopBridge.Domain.Entities;
using ShopBridge.Infra.Persistence;
using ShopBridge.Tests.Integration.Infrastructure;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace ShopBridge.Tests.Integration;

[Collection(IntegrationTestCollection.Name)]
public class ProductApiTests
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public ProductApiTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetProducts_Should_Return_SuccessfulResponse()
    {
        var response = await _client.GetAsync("/api/Product");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json",
            response.Content.Headers.ContentType?.MediaType);

        var result = await response.Content
            .ReadFromJsonAsync<ApiResponse<PaginationResponse<ProductDto>>>();

        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
    }

    [Fact]
    public async Task GetProductById_Should_Return_Product_When_Exists()
    {
        var (product, categoryId) = await CreateProductAsync(
            "Integration Test Product", 125.50m, 10);

        try
        {
            var response = await _client.GetAsync(
                $"/api/Product/{product.Id}");

            var result = await response.Content
                .ReadFromJsonAsync<ApiResponse<ProductDto?>>();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(result);
            Assert.True(result.Success);
            Assert.NotNull(result.Data);

            Assert.Equal(product.Id, result.Data.Id);
            Assert.Equal("Integration Test Product", result.Data.Name);
            Assert.Equal(125.50m, result.Data.Price);
            Assert.Equal(10, result.Data.Stock);
            Assert.Equal(categoryId, result.Data.CategoryId);
        }
        finally
        {
            await CleanupProductAsync(product.Id, categoryId);
        }
    }

    [Fact]
    public async Task CreateProduct_Should_Create_Product_And_Return_CreatedResponse()
    {
        var categoryId = await CreateCategoryAsync();
        Guid productId = Guid.Empty;

        try
        {
            var command = new
            {
                Name = "Created By Integration Test",
                Price = 250.75m,
                Stock = 20,
                CategoryId = categoryId
            };

            var response = await _client.PostAsJsonAsync(
                "/api/Product", command);

            var responseBody = await response.Content.ReadAsStringAsync();

            Assert.True(
                response.StatusCode == HttpStatusCode.OK,
                $"Status: {response.StatusCode}\nResponse Body: {responseBody}");

            var result = await response.Content
                .ReadFromJsonAsync<ApiResponse<Guid>>();

            Assert.NotNull(result);
            Assert.True(result.Success);
            Assert.NotEqual(Guid.Empty, result.Data);

            productId = result.Data;

            var getResponse = await _client.GetAsync(
                $"/api/Product/{productId}");

            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            var productResult = await getResponse.Content
                .ReadFromJsonAsync<ApiResponse<ProductDto?>>();

            Assert.NotNull(productResult);
            Assert.True(productResult.Success);
            Assert.NotNull(productResult.Data);

            Assert.Equal(productId, productResult.Data.Id);
            Assert.Equal(command.Name, productResult.Data.Name);
            Assert.Equal(command.Price, productResult.Data.Price);
            Assert.Equal(command.Stock, productResult.Data.Stock);
            Assert.Equal(categoryId, productResult.Data.CategoryId);
        }
        finally
        {
            await CleanupProductAsync(productId, categoryId);
        }
    }

    [Theory]
    [InlineData("", 100, 10)]
    [InlineData("Valid Product", 0, 10)]
    [InlineData("Valid Product", 100, -1)]
    public async Task CreateProduct_Should_Return_BadRequest_When_Input_Is_Invalid(
        string name,
        decimal price,
        int stock)
    {
        var categoryId = await CreateCategoryAsync();

        try
        {
            var command = new
            {
                Name = name,
                Price = price,
                Stock = stock,
                CategoryId = categoryId
            };

            var response = await _client.PostAsJsonAsync(
                "/api/Product", command);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
        finally
        {
            await CleanupCategoryAsync(categoryId);
        }
    }

    [Fact]
    public async Task UpdateProduct_Should_Update_Product_And_Return_Success()
    {
        var (product, _) = await CreateProductAsync(
            "Old Laptop", 1000, 5);

        var newCategoryId = await CreateCategoryAsync();

        try
        {
            var request = new
            {
                name = "New Laptop",
                price = 1500,
                categoryId = newCategoryId
            };

            var response = await _client.PutAsJsonAsync(
                $"/api/Product/{product.Id}", request);

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            using var scope = _factory.Services.CreateScope();

            var dbContext = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            var updatedProduct = await dbContext.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == product.Id);

            updatedProduct.Should().NotBeNull();
            updatedProduct!.Name.Should().Be("New Laptop");
            updatedProduct.Price.Should().Be(1500);
            updatedProduct.Stock.Should().Be(5);
            updatedProduct.CategoryId.Should().Be(newCategoryId);
        }
        finally
        {
            await CleanupProductAsync(product.Id, product.CategoryId);
            await CleanupCategoryAsync(newCategoryId);
        }
    }

    [Theory]
    [InlineData("", 1500)]
    [InlineData("Valid Laptop", 0)]
    public async Task UpdateProduct_Should_Return_BadRequest_For_Invalid_Input(
        string name,
        decimal price)
    {
        var (product, _) = await CreateProductAsync(
            "Old Laptop", 1000, 5);

        try
        {
            var request = new
            {
                name,
                price,
                categoryId = product.CategoryId
            };

            var response = await _client.PutAsJsonAsync(
                $"/api/Product/{product.Id}", request);

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
        finally
        {
            await CleanupProductAsync(product.Id, product.CategoryId);
        }
    }

    [Fact]
    public async Task DeleteProduct_Should_Soft_Delete_Product()
    {
        var (product, categoryId) = await CreateProductAsync(
            "Delete Test Product", 100, 5);

        try
        {
            var response = await _client.DeleteAsync(
                $"/api/Product/{product.Id}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            using var scope = _factory.Services.CreateScope();

            var dbContext = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            var deletedProduct = await dbContext.Products
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == product.Id);

            deletedProduct.Should().NotBeNull();
            deletedProduct!.DDate.Should().NotBeNull();
        }
        finally
        {
            await CleanupProductAsync(product.Id, categoryId);
        }
    }

    [Fact]
    public async Task GetProducts_Should_Not_Return_Deleted_Product()
    {
        var (product, categoryId) = await CreateProductAsync(
            "Deleted Product", 100, 5);

        try
        {
            var deleteResponse = await _client.DeleteAsync(
                $"/api/Product/{product.Id}");

            deleteResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var response = await _client.GetAsync("/api/Product");

            var result = await response.Content
                .ReadFromJsonAsync<ApiResponse<PaginationResponse<ProductDto>>>();

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var data = result?.Data
                ?? throw new InvalidOperationException(
                    "API response data should not be null.");
            
            result.Data.Items.Should().NotContain(p => p.Id == product.Id);
        }
        finally
        {
            await CleanupProductAsync(product.Id, categoryId);
        }
    }

    [Fact]
    public async Task DeleteProduct_Should_Return_NotFound_When_Product_Does_Not_Exist()
    {
        var response = await _client.DeleteAsync(
            $"/api/Product/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<Guid> CreateCategoryAsync()
    {
        using var scope = _factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var category = new Category(
            $"Test Category {Guid.NewGuid():N}");

        await dbContext.Categories.AddAsync(category);
        await dbContext.SaveChangesAsync();

        return category.Id;
    }

    private async Task<(Product Product, Guid CategoryId)> CreateProductAsync(
        string name,
        decimal price,
        int stock)
    {
        using var scope = _factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var category = new Category(
            $"Test Category {Guid.NewGuid():N}");

        var product = new Product(
            name, price, stock, category.Id);

        await dbContext.Categories.AddAsync(category);
        await dbContext.Products.AddAsync(product);
        await dbContext.SaveChangesAsync();

        return (product, category.Id);
    }

    private async Task CleanupProductAsync(
        Guid productId,
        Guid categoryId)
    {
        using var scope = _factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        await dbContext.Products
            .IgnoreQueryFilters()
            .Where(x => x.Id == productId)
            .ExecuteDeleteAsync();

        await dbContext.Categories
            .IgnoreQueryFilters()
            .Where(x => x.Id == categoryId)
            .ExecuteDeleteAsync();
    }

    private async Task CleanupCategoryAsync(Guid categoryId)
    {
        using var scope = _factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        await dbContext.Categories
            .IgnoreQueryFilters()
            .Where(x => x.Id == categoryId)
            .ExecuteDeleteAsync();
    }
}
