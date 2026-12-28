using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using ShopBridge.Application.Common.Constants;
using ShopBridge.Application.Common.Mapping;
using ShopBridge.Application.Features.Authentication.Commands.Login;
using ShopBridge.Domain.Entities;
using ShopBridge.Infra.Identity;
using ShopBridge.Infra.Persistence;
using ShopBridge.Tests.Integration.Infrastructure;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ShopBridge.Tests.Integration;

[Collection(AuthorizationTestCollection.AuthorizationName)]
public class AuthorizationApiTests
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory
        .AuthorizationWebApplicationFactory _factory;

    public AuthorizationApiTests(
        CustomWebApplicationFactory.AuthorizationWebApplicationFactory factory)
    {
        _factory = factory;

        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetProducts_WithoutToken_Should_Return_Ok()
    {
        // Act
        var response = await _client.GetAsync("/api/Product");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetProducts_WithCustomerToken_Should_Return_Ok()
    {
        var user = await CreateUserAsync(RoleNames.Customer);

        try
        {
            var token = await GetAccessTokenAsync(
                user.Email,
                user.Password);

            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                "/api/Product");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _client.SendAsync(request);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
        finally
        {
            await CleanupUserAsync(user.UserId);
        }
    }

    [Fact]
    public async Task CreateProduct_WithoutToken_Should_Return_Unauthorized()
    {
        // Act
        var response = await SendCreateProductRequestAsync();

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_WithInvalidToken_Should_Return_Unauthorized()
    {
        // Act
        var response = await SendCreateProductRequestAsync(
            "invalid.jwt.token");

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_WithCustomerToken_Should_Return_Forbidden()
    {
        var user = await CreateUserAsync(RoleNames.Customer);

        try
        {
            var token = await GetAccessTokenAsync(
                user.Email,
                user.Password);

            var response = await SendCreateProductRequestAsync(token);

            Assert.Equal(
                HttpStatusCode.Forbidden,
                response.StatusCode);
        }
        finally
        {
            await CleanupUserAsync(user.UserId);
        }
    }

    [Fact]
    public async Task CreateProduct_WithAdminToken_Should_Return_Ok()
    {
        var user = await CreateUserAsync(RoleNames.Admin);

        var category = new Category(
            $"Authorization Test Category {Guid.NewGuid():N}");

        Guid productId = Guid.Empty;

        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            await dbContext.Categories.AddAsync(category);
            await dbContext.SaveChangesAsync();
        }

        try
        {
            var token = await GetAccessTokenAsync(
                user.Email,
                user.Password);

            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

            Assert.Equal("ShopBridge.Tests", jwt.Issuer);
            Assert.Contains("ShopBridge.Tests", jwt.Audiences);

            Assert.Equal(
                SecurityAlgorithms.HmacSha256,
                jwt.Header.Alg);

            var response = await SendCreateProductRequestAsync(
                token,
                category.Id);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content
                .ReadFromJsonAsync<ApiResponse<Guid>>();

            Assert.NotNull(result);
            Assert.True(result.Success);
            Assert.NotEqual(Guid.Empty, result.Data);

            productId = result.Data;
        }
        finally
        {
            await CleanupProductAsync(productId, category.Id);
            await CleanupUserAsync(user.UserId);
        }
    }

    private async Task<(Guid UserId, string Email, string Password)>
        CreateUserAsync(string role)
    {
        const string password = "TestPassword123";

        var email = $"test-{Guid.NewGuid():N}@shopbridge.com";

        using var scope = _factory.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = "Integration",
            LastName = "Test"
        };

        var createResult = await userManager.CreateAsync(
            user,
            password);

        if (!createResult.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(
                    ", ",
                    createResult.Errors.Select(x => x.Description)));
        }

        var roleResult = await userManager.AddToRoleAsync(
            user,
            role);

        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);

            throw new InvalidOperationException(
                string.Join(
                    ", ",
                    roleResult.Errors.Select(x => x.Description)));
        }

        return (user.Id, email, password);
    }

    private async Task<string> GetAccessTokenAsync(
        string email,
        string password)
    {
        var response = await _client.PostAsJsonAsync(
            "/api/Authentication/login",
            new
            {
                email,
                password
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<ApiResponse<LoginResponse>>();

        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.False(
            string.IsNullOrWhiteSpace(result.Data.AccessToken));

        return result.Data.AccessToken;
    }

    private async Task<HttpResponseMessage> SendCreateProductRequestAsync(
        string? token = null,
        Guid? categoryId = null)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/Product")
        {
            Content = JsonContent.Create(new
            {
                name = "Authorization Test Product",
                price = 150,
                stock = 10,
                categoryId = categoryId ?? Guid.NewGuid()
            })
        };

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        return await _client.SendAsync(request);
    }

    private async Task CleanupUserAsync(Guid userId)
    {
        using var scope = _factory.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var user = await userManager.FindByIdAsync(
            userId.ToString());

        if (user is not null)
        {
            await userManager.DeleteAsync(user);
        }
    }

    private async Task CleanupProductAsync(
        Guid productId,
        Guid categoryId)
    {
        using var scope = _factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        if (productId != Guid.Empty)
        {
            await dbContext.Products
                .IgnoreQueryFilters()
                .Where(x => x.Id == productId)
                .ExecuteDeleteAsync();
        }

        await dbContext.Categories
            .IgnoreQueryFilters()
            .Where(x => x.Id == categoryId)
            .ExecuteDeleteAsync();
    }
}