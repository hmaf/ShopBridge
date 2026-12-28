
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using ShopBridge.Application.Common.Constants;
using ShopBridge.Infra.Authentication;
using ShopBridge.Infra.Persistence;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;

namespace ShopBridge.Tests.Integration.Infrastructure;

public class CustomWebApplicationFactory
    : WebApplicationFactory<global::Program>
{
    private readonly string _defaultConnection;
    private readonly string _logsConnection;
    private readonly bool _useTestAuthentication;

    private const string TestJwtIssuer = "ShopBridge.Tests";
    private const string TestJwtAudience = "ShopBridge.Tests";

    private const string TestJwtSecretKey =
        "ShopBridge-Integration-Test-Secret-Key-2026";

    private const string TestAuthenticationScheme = "Test";

    public CustomWebApplicationFactory()
        : this(useTestAuthentication: true)
    {
    }

    protected CustomWebApplicationFactory(bool useTestAuthentication)
    {
        _useTestAuthentication = useTestAuthentication;

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile(
                "appsettings.json",
                optional: false,
                reloadOnChange: false)
            .AddEnvironmentVariables()
            .Build();

        _defaultConnection =
            configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "DefaultConnection is not configured for integration tests.");

        _logsConnection =
            configuration.GetConnectionString("LogsConnection")
                ?? throw new InvalidOperationException(
                    "LogsConnection is not configured for integration tests.");

        ValidateDatabase(
            _defaultConnection,
            "DefaultConnection",
            "shopbridge_test_db");

        ValidateDatabase(
            _logsConnection,
            "LogsConnection",
            "shopbridge_test_logs_db");
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.ConfigureWebHost(webHost =>
        {
            // Test configuration must be applied before Program.cs
            // builds the application services.
            webHost.ConfigureAppConfiguration((_, configuration) =>
            {
                configuration.AddInMemoryCollection(
                    new Dictionary<string, string?>
                    {
                        ["ConnectionStrings:DefaultConnection"] =
                            _defaultConnection,

                        ["ConnectionStrings:LogsConnection"] =
                            _logsConnection,

                        ["Jwt:Issuer"] = TestJwtIssuer,
                        ["Jwt:Audience"] = TestJwtAudience,
                        ["Jwt:SecretKey"] = TestJwtSecretKey,
                        ["Jwt:ExpirationInMinutes"] = "60"
                    });
            });

            webHost.ConfigureTestServices(services =>
            {
                services.PostConfigure<JwtOptions>(options =>
                {
                    options.Issuer = TestJwtIssuer;
                    options.Audience = TestJwtAudience;
                    options.SecretKey = TestJwtSecretKey;
                    options.ExpirationInMinutes = 60;
                });

                services.PostConfigure<JwtBearerOptions>(
                    JwtBearerDefaults.AuthenticationScheme,
                    options =>
                    {
                        options.TokenValidationParameters.IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(TestJwtSecretKey));

                        options.TokenValidationParameters.ValidIssuer =
                            TestJwtIssuer;

                        options.TokenValidationParameters.ValidAudience =
                            TestJwtAudience;
                    });

                if (_useTestAuthentication)
                {
                    services
                        .AddAuthentication(options =>
                        {
                            options.DefaultScheme =
                                TestAuthenticationScheme;

                            options.DefaultAuthenticateScheme =
                                TestAuthenticationScheme;

                            options.DefaultChallengeScheme =
                                TestAuthenticationScheme;

                            options.DefaultForbidScheme =
                                TestAuthenticationScheme;
                        })
                        .AddScheme<
                            AuthenticationSchemeOptions,
                            TestAuthenticationHandler>(
                            TestAuthenticationScheme,
                            _ => { });
                }
            });
        });

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_defaultConnection)
            .Options;

        using (var dbContext = new AppDbContext(options))
        {
            dbContext.Database.Migrate();
        }

        return base.CreateHost(builder);
    }
    private static void ValidateDatabase(
        string connectionString,
        string connectionName,
        string expectedDatabase)
    {
        var connection =
            new NpgsqlConnectionStringBuilder(connectionString);

        if (!string.Equals(
                connection.Database,
                expectedDatabase,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Integration tests must use '{expectedDatabase}' " +
                $"for {connectionName}.");
        }
    }

    private sealed class TestAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        Microsoft.Extensions.Logging.ILoggerFactory logger,
        UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(
            options,
            logger,
            encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var claims = new[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    "integration-test-admin"),

                new Claim(
                    ClaimTypes.Name,
                    "integration-test-admin"),

                new Claim(
                    ClaimTypes.Role,
                    RoleNames.Admin)
            };

            var identity = new ClaimsIdentity(claims, Scheme.Name);

            var principal = new ClaimsPrincipal(identity);

            var ticket = new AuthenticationTicket(
                principal,
                Scheme.Name);

            return Task.FromResult(
                AuthenticateResult.Success(ticket));
        }
    }

    public sealed class AuthorizationWebApplicationFactory
        : CustomWebApplicationFactory
    {
        public AuthorizationWebApplicationFactory()
            : base(useTestAuthentication: false)
        {
        }
    }
}
