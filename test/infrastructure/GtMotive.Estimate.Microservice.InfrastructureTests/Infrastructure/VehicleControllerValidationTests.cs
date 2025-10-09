using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace GtMotive.Estimate.Microservice.InfrastructureTests;

public sealed class VehicleControllerValidationTests : IClassFixture<WebApplicationFactory<Host.Program>>
{
    private readonly HttpClient client;

    public VehicleControllerValidationTests(WebApplicationFactory<Host.Program> factory)
    {
        this.client = factory?.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
        });
    }

    [Fact]
    public async Task CreateVehicleShouldReturn400WhenPlateIsMissing()
    {
        var body = new
        {
            manufactureDate = "2020-05-10T00:00:00Z",
            type = 1,
        };

        var response = await this.client.PostAsJsonAsync("/vehicle", body).ConfigureAwait(false);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var payload = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        payload.Should().Contain("One or more validation errors occurred")
               .And.Contain("Plate");
    }
}
