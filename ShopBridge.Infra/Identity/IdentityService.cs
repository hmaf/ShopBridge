
using Mapster;
using Microsoft.AspNetCore.Identity;
using ShopBridge.Application.Abstractions.Identity;
using ShopBridge.Application.Features.Authentication.Commands.Register;
using ShopBridge.Domain.Exceptions;

namespace ShopBridge.Infra.Identity;

public class IdentityService(
    UserManager<ApplicationUser> userManager) : IIdentityService
{
    public async Task<Guid> RegisterAsync(
        RegisterCommand request, 
        CancellationToken cancellationToken)
    {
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

        return user.Id;
    }
}
