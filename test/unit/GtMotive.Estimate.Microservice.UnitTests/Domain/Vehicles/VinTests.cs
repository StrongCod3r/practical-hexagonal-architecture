using FluentAssertions;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.Domain.Vehicles
{
    /// <summary>
    /// Unit tests for <see cref="Vin"/>.
    /// </summary>
    public sealed class VinTests
    {
        /// <summary>
        /// Verifies that VIN values are normalized.
        /// </summary>
        [Fact]
        public void ConstructorNormalizesVin()
        {
            var vin = new Vin(" wvwzzz1jzxw000001 ");

            vin.Value.Should().Be("WVWZZZ1JZXW000001");
        }

        /// <summary>
        /// Verifies that malformed VIN values are rejected.
        /// </summary>
        /// <param name="value">Malformed VIN.</param>
        [Theory]
        [InlineData("")]
        [InlineData("WVWZZZ1JZXW00001")]
        [InlineData("WVWZZZ1JZXW00000I")]
        public void ConstructorRejectsMalformedVin(string value)
        {
            var action = () => new Vin(value);

            action.Should()
                .Throw<VehicleDomainException>()
                .Which.Error.Should()
                .Be(VehicleDomainError.InvalidVin);
        }
    }
}
