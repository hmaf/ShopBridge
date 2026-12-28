
using Xunit;

namespace ShopBridge.Tests.Integration.Infrastructure;

[CollectionDefinition(Name, DisableParallelization = true)]
public class IntegrationTestCollection
    : ICollectionFixture<CustomWebApplicationFactory>
{
    public const string Name = "Integration";
}

[CollectionDefinition(AuthorizationName, DisableParallelization = true)]
public class AuthorizationTestCollection
    : ICollectionFixture<
        CustomWebApplicationFactory.AuthorizationWebApplicationFactory>
{
    public const string AuthorizationName = "Authorization";
}
