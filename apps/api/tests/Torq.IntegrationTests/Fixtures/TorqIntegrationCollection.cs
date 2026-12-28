using Xunit;

namespace Torq.IntegrationTests.Fixtures;

[CollectionDefinition(Name)]
public sealed class TorqIntegrationCollection : ICollectionFixture<TorqApiFactory>
{
    public const string Name = "TorqIntegration";
}
