using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ShopBridge.Application.Abstractions.Identity;
using ShopBridge.Application.Common.Constants;
using ShopBridge.Application.Features.Authentication.Commands.Login;
using ShopBridge.Application.Features.Authentication.Commands.Register;
using ShopBridge.Domain.Exceptions;
using ShopBridge.Infra.Authentication;
using ShopBridge.Infra.Persistence;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ShopBridge.Infra.Identity;

public class IdentityService(
    UserManager<ApplicationUser> userManager,
    IOptions<JwtOptions> jwtOptions,
    AppDbContext dbContext) : IIdentityService
{
    public async Task<LoginResponse> LoginAsync(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await userManager.FindByEmailAsync(request.email);

        if (user is null ||
            !await userManager.CheckPasswordAsync(user, request.password))
        {
            BusinessException.Throw(
                612221452,
                "Invalid email or password.",
                BusinessErrorType.Unauthorized);
        }

        var response = await CreateTokenPairAsync(
            user!,
            cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);

        return response;
    }

    public async Task<Guid> RegisterAsync(
        RegisterCommand request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = request.Adapt<ApplicationUser>();

        user.UserName = request.Email;

        var result = await userManager.CreateAsync(
            user,
            request.Password);

        if (!result.Succeeded)
        {
            var errors = result.Errors.ToList();

            if (errors.Any(x =>
                x.Code is "DuplicateEmail" or "DuplicateUserName"))
            {
                BusinessException.Throw(
                    612221448,
                    "This email is already registered.",
                    BusinessErrorType.Conflict);
            }

            BusinessException.Throw(
                612221451,
                string.Join(" ", errors.Select(x => x.Description)),
                BusinessErrorType.Validation);
        }

        var roleResult = await userManager.AddToRoleAsync(
            user,
            RoleNames.Customer);

        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);

            throw new InvalidOperationException(
                "Failed to assign Customer role to the new user.");
        }

        return user.Id;
    }

    public async Task<LoginResponse> RefreshAsync(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            BusinessException.Throw(
                612221453,
                "Invalid refresh token.",
                BusinessErrorType.Unauthorized);
        }

        await using var transaction =
            await dbContext.Database.BeginTransactionAsync(
                cancellationToken);

        var tokenHash = HashToken(refreshToken);

        var storedToken = await dbContext.RefreshTokens
            .SingleOrDefaultAsync(
                x => x.TokenHash == tokenHash,
                cancellationToken);

        if (storedToken is null ||
            storedToken.RevokedAt.HasValue ||
            storedToken.ExpiresAt <= DateTime.Now)
        {
            BusinessException.Throw(
                612221453,
                "Invalid or expired refresh token.",
                BusinessErrorType.Unauthorized);
        }

        // Atomic consumption prevents concurrent reuse.
        var affectedRows = await dbContext.RefreshTokens
            .Where(x =>
                x.Id == storedToken.Id &&
                x.RevokedAt == null &&
                x.ExpiresAt > DateTime.Now)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    x => x.RevokedAt,
                    DateTime.Now),
                cancellationToken);

        if (affectedRows == 0)
        {
            BusinessException.Throw(
                612221453,
                "Refresh token has already been used.",
                BusinessErrorType.Unauthorized);
        }

        var user = await userManager.FindByIdAsync(
            storedToken.UserId.ToString());

        if (user is null)
        {
            BusinessException.Throw(
                612221453,
                "Invalid refresh token.",
                BusinessErrorType.Unauthorized);
        }

        var response = await CreateTokenPairAsync(
            user!,
            cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return response;
    }

    public async Task RevokeRefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(refreshToken))
            return;

        var tokenHash = HashToken(refreshToken);

        await dbContext.RefreshTokens
            .Where(x =>
                x.TokenHash == tokenHash &&
                x.RevokedAt == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    x => x.RevokedAt,
                    DateTime.Now),
                cancellationToken);
    }


    private async Task<LoginResponse> CreateTokenPairAsync(
        ApplicationUser user,
        CancellationToken cancellationToken)
    {
        var now = DateTime.Now;

        var expiresAt = now.AddMinutes(
            jwtOptions.Value.ExpirationInMinutes);

        var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new(ClaimTypes.Email, user.Email!),
        new(ClaimTypes.Name, user.UserName!),
        new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

        var roles = await userManager.GetRolesAsync(user);

        claims.AddRange(
            roles.Select(role => new Claim(
                ClaimTypes.Role,
                role)));

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtOptions.Value.SecretKey));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtOptions.Value.Issuer,
            audience: jwtOptions.Value.Audience,
            claims: claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: credentials);

        var accessToken = new JwtSecurityTokenHandler()
            .WriteToken(token);

        var rawRefreshToken = GenerateRefreshToken();

        var refreshTokenNow = DateTime.UtcNow;

        var refreshTokenExpiresAt = refreshTokenNow.AddDays(
            jwtOptions.Value.RefreshTokenExpirationInDays);

        dbContext.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = HashToken(rawRefreshToken),
            CreatedAt = refreshTokenNow,
            ExpiresAt = refreshTokenExpiresAt
        });

        return new LoginResponse
        {
            UserId = user.Id,
            AccessToken = accessToken,
            ExpiresAt = expiresAt,
            RefreshToken = rawRefreshToken,
            RefreshTokenExpiresAt = refreshTokenExpiresAt
        };
    }


    private static string GenerateRefreshToken()
    {
        return Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64));
    }

    private static string HashToken(string token)
    {
        var hash = SHA256.HashData(
            Encoding.UTF8.GetBytes(token));

        return Convert.ToHexString(hash);
    }

    
}