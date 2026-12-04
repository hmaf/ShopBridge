using Xunit;

namespace ShopBridge.Tests.Integration.Infrastructure;

[CollectionDefinition(Name)]
public class IntegrationTestCollection
    : ICollectionFixture<CustomWebApplicationFactory>
{
    public const string Name = "Integration";
}
