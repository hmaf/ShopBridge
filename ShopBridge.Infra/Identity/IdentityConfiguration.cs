using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShopBridge.Application.Common.Constants;
using ShopBridge.Infra.Persistence;

namespace ShopBridge.Infra.Identity;

public static class IdentityConfiguration
{
    public static void AddIdentityConfiguration(
        IServiceCollection services)
    {
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = false;

            options.User.RequireUniqueEmail = true;
        })
        .AddRoles<IdentityRole<Guid>>()
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();
    }

    public static async Task SeedRolesAsync(
        IServiceProvider serviceProvider,
        IConfiguration configuration)
    {
        using var scope = serviceProvider.CreateScope();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var roles = new[]
        {
            RoleNames.Admin,
            RoleNames.Customer
        };

        foreach (var role in roles)
        {
            if (await roleManager.RoleExistsAsync(role))
                continue;

            var result = await roleManager.CreateAsync(
                new IdentityRole<Guid>(role));

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Failed to create role '{role}': " +
                    string.Join(", ", result.Errors.Select(x => x.Description)));
            }
        }

        var adminUserIdValue = configuration["BootstrapAdmin:UserId"];

        if (string.IsNullOrWhiteSpace(adminUserIdValue))
            return;

        if (!Guid.TryParse(adminUserIdValue, out var adminUserId))
        {
            throw new InvalidOperationException(
                "BootstrapAdmin:UserId must be a valid GUID.");
        }

        var adminUser = await userManager.FindByIdAsync(
            adminUserId.ToString());

        if (adminUser is null)
            throw new InvalidOperationException(
                "Bootstrap admin user was not found.");

        if (await userManager.IsInRoleAsync(
            adminUser,
            RoleNames.Admin))
        {
            return;
        }

        var adminResult = await userManager.AddToRoleAsync(
            adminUser,
            RoleNames.Admin);

        if (!adminResult.Succeeded)
        {
            throw new InvalidOperationException(
                "Failed to assign Admin role: " +
                string.Join(", ", adminResult.Errors.Select(x => x.Description)));
        }
    }
}
