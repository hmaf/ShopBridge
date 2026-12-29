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
using System.Security.Claims;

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

    #region Register Tests

    [Fact]
    public async Task Register_WithValidData_Should_Return_Ok_And_Create_Customer()
    {
        var email = CreateUniqueEmail();
        const string password = "TestPassword123";

        try
        {
            // Act
            using var response = await RegisterAsync(
                email,
                password);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content
                .ReadFromJsonAsync<ApiResponse<Guid>>();

            Assert.NotNull(result);
            Assert.True(result.Success);
            Assert.NotEqual(Guid.Empty, result.Data);

            using var scope = _factory.Services.CreateScope();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var user = await userManager.FindByIdAsync(
                result.Data.ToString());

            Assert.NotNull(user);
            Assert.Equal(email, user.Email);

            var roles = await userManager.GetRolesAsync(user);

            Assert.Contains(RoleNames.Customer, roles);
        }
        finally
        {
            await CleanupUserByEmailAsync(email);
        }
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_Should_Return_Conflict()
    {
        var email = CreateUniqueEmail();
        const string password = "TestPassword123";

        try
        {
            // Arrange
            using var firstResponse = await RegisterAsync(
                email,
                password);

            Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);

            // Act
            using var secondResponse = await RegisterAsync(
                email,
                password);

            // Assert
            Assert.Equal(
                HttpStatusCode.Conflict,
                secondResponse.StatusCode);
        }
        finally
        {
            await CleanupUserByEmailAsync(email);
        }
    }

    [Theory]
    [InlineData("", "Test", "TestPassword123")]
    [InlineData("Integration", "", "TestPassword123")]
    [InlineData("Integration", "Test", "123")]
    public async Task Register_WithInvalidData_Should_Return_BadRequest(
        string firstName,
        string lastName,
        string password)
    {
        // Act
        using var response = await _client.PostAsJsonAsync(
            "/api/Authentication/register",
            new
            {
                firstName = firstName,
                lastName = lastName,
                email = CreateUniqueEmail(),
                password = password
            });

        // Assert
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }
    #endregion

    #region Login Tests

    [Fact]
    public async Task Login_WithValidCredentials_Should_Return_Valid_Jwt()
    {
        var user = await CreateUserAsync(RoleNames.Customer);

        try
        {
            // Act
            using var response = await LoginAsync(
                user.Email,
                user.Password);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content
                .ReadFromJsonAsync<ApiResponse<LoginResponse>>();

            Assert.NotNull(result);
            Assert.True(result.Success);
            Assert.NotNull(result.Data);

            Assert.Equal(user.UserId, result.Data.UserId);

            Assert.False(
                string.IsNullOrWhiteSpace(result.Data.AccessToken));

            Assert.True(result.Data.ExpiresAt > DateTime.Now);

            var jwt = new JwtSecurityTokenHandler()
                .ReadJwtToken(result.Data.AccessToken);

            Assert.Equal("ShopBridge.Tests", jwt.Issuer);
            Assert.Contains("ShopBridge.Tests", jwt.Audiences);

            Assert.Equal(
                SecurityAlgorithms.HmacSha256,
                jwt.Header.Alg);

            Assert.Contains(
                jwt.Claims,
                claim =>
                    claim.Type == ClaimTypes.NameIdentifier &&
                    claim.Value == user.UserId.ToString());

            Assert.Contains(
                jwt.Claims,
                claim =>
                    claim.Type == ClaimTypes.Role &&
                    claim.Value == RoleNames.Customer);
        }
        finally
        {
            await CleanupUserAsync(user.UserId);
        }
    }

    [Fact]
    public async Task Login_WithInvalidPassword_Should_Return_Unauthorized()
    {
        var user = await CreateUserAsync(RoleNames.Customer);

        try
        {
            // Act
            using var response = await LoginAsync(
                user.Email,
                "WrongPassword123");

            // Assert
            Assert.Equal(
                HttpStatusCode.Unauthorized,
                response.StatusCode);
        }
        finally
        {
            await CleanupUserAsync(user.UserId);
        }
    }

    [Fact]
    public async Task Login_WithNonExistingEmail_Should_Return_Unauthorized()
    {
        // Act
        using var response = await LoginAsync(
            CreateUniqueEmail(),
            "TestPassword123");

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Theory]
    [InlineData("", "TestPassword123")]
    [InlineData("invalid-email", "TestPassword123")]
    [InlineData("valid@email.com", "")]
    public async Task Login_WithInvalidData_Should_Return_BadRequest(
        string email,
        string password)
    {
        // Act
        using var response = await LoginAsync(email, password);


        // Assert
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }
    #endregion

    #region Authorization Tests

    [Fact]
    public async Task GetProducts_WithoutToken_Should_Return_Ok()
    {
        // Act
        using var response = await _client.GetAsync("/api/Product");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_WithoutToken_Should_Return_Unauthorized()
    {
        // Act
        using var response = await SendCreateProductRequestAsync();

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_WithInvalidToken_Should_Return_Unauthorized()
    {
        // Act
        using var response = await SendCreateProductRequestAsync(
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

            using var response = await SendCreateProductRequestAsync(token);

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

        Guid? categoryId = null;
        Guid productId = Guid.Empty;

        try
        {
            var category = new Category(
                $"Authorization Test Category {Guid.NewGuid():N}");

            using (var scope = _factory.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider
                    .GetRequiredService<AppDbContext>();

                await dbContext.Categories.AddAsync(category);
                await dbContext.SaveChangesAsync();
            }

            categoryId = category.Id;

            var token = await GetAccessTokenAsync(
                user.Email,
                user.Password);

            using var response = await SendCreateProductRequestAsync(
                token,
                categoryId);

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
            if (categoryId.HasValue)
            {
                await CleanupProductAsync(
                    productId,
                    categoryId.Value);
            }

            await CleanupUserAsync(user.UserId);
        }
    }
    #endregion

    private async Task<HttpResponseMessage> RegisterAsync(
        string email,
        string password)
    {
        return await _client.PostAsJsonAsync(
            "/api/Authentication/register",
            new
            {
                firstName = "Integration",
                lastName = "Test",
                email,
                password
            });
    }

    private async Task<HttpResponseMessage> LoginAsync(
        string email,
        string password)
    {
        return await _client.PostAsJsonAsync(
            "/api/Authentication/login",
            new
            {
                email,
                password
            });
    }

    private async Task<(Guid UserId, string Email, string Password)>
        CreateUserAsync(string role)
    {
        const string password = "TestPassword123";

        var email = CreateUniqueEmail();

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
        using var response = await LoginAsync(email, password);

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

    private async Task CleanupUserByEmailAsync(string email)
    {
        using var scope = _factory.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var user = await userManager.FindByEmailAsync(email);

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

    private static string CreateUniqueEmail()
    {
        return $"test-{Guid.NewGuid():N}@shopbridge.com";
    }
}
