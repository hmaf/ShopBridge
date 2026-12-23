
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ShopBridge.Application.Abstractions.Identity;
using ShopBridge.Application.Common.Constants;
using ShopBridge.Application.Features.Authentication.Commands.Login;
using ShopBridge.Application.Features.Authentication.Commands.Register;
using ShopBridge.Domain.Exceptions;
using ShopBridge.Infra.Authentication;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ShopBridge.Infra.Identity;

public class IdentityService(
    UserManager<ApplicationUser> userManager,
    IOptions<JwtOptions> jwtOptions) : IIdentityService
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

        var expiresAt = DateTime.Now.AddMinutes(
            jwtOptions.Value.ExpirationInMinutes);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user!.Id.ToString()),
            new(ClaimTypes.Email, user.Email!),
            new(ClaimTypes.Name, user.UserName!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var roles = await userManager.GetRolesAsync(user!);

        claims.AddRange(
            roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtOptions.Value.SecretKey));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtOptions.Value.Issuer,
            audience: jwtOptions.Value.Audience,
            claims: claims,
            notBefore: DateTime.Now,
            expires: expiresAt,
            signingCredentials: credentials);

        var accessToken = new JwtSecurityTokenHandler()
            .WriteToken(token);

        return new LoginResponse
        {
            UserId = user.Id,
            AccessToken = accessToken,
            ExpiresAt = expiresAt
        };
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
}
