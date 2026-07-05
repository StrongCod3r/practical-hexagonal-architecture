using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FluentAssertions;
using GtMotive.Estimate.Microservice.InfrastructureTests.Infrastructure;
using Xunit;

namespace GtMotive.Estimate.Microservice.InfrastructureTests.Specs
{
    /// <summary>
    /// Host-level validation tests for vehicle endpoints.
    /// </summary>
    [Collection(TestCollections.TestServer)]
    public sealed class VehicleValidationTests(GenericInfrastructureTestServerFixture fixture)
    {
        /// <summary>
        /// Ensures an incomplete create request is rejected before use-case execution.
        /// </summary>
        /// <returns>Task representing the asynchronous test.</returns>
        [Fact]
        public async Task CreateWithoutVinReturnsBadRequest()
        {
            using var client = fixture.Server.CreateClient();

            var response = await client.PostAsJsonAsync(
                "/api/v1/vehicles",
                new
                {
                    LicensePlate = "1234ABC",
                    Model = "Golf",
                    ManufactureDate = "2025-01-01",
                });

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            response.Content.Headers.ContentType?.MediaType
                .Should().Be("application/problem+json");
        }
    }
}
