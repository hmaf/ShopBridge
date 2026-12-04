
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;
using ShopBridge.Infra.Persistence;

namespace ShopBridge.Tests.Integration.Infrastructure;

public sealed class CustomWebApplicationFactory
    : WebApplicationFactory<global::Program>
{
    private readonly string _defaultConnection;
    private readonly string _logsConnection;

    public CustomWebApplicationFactory()
    {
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
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] =
                        _defaultConnection,

                    ["ConnectionStrings:LogsConnection"] =
                        _logsConnection
                });
        });

        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        dbContext.Database.Migrate();

        return host;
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
}
