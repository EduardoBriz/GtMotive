using Xunit;

namespace GtMotive.Estimate.Microservice.InfrastructureTests.Infrastructure
{
    [Collection(TestCollections.TestServer)]
    public abstract class InfrastructureTestBase
    {
        protected InfrastructureTestBase(GenericInfrastructureTestServerFixture fixture)
        {
            this.Fixture = fixture;
        }

        protected GenericInfrastructureTestServerFixture Fixture { get; }
    }
}
