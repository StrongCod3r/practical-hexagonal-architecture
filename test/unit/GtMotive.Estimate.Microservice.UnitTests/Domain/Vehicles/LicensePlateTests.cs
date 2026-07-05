using FluentAssertions;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.Domain.Vehicles
{
    /// <summary>
    /// Unit tests for <see cref="LicensePlate"/>.
    /// </summary>
    public sealed class LicensePlateTests
    {
        /// <summary>
        /// Verifies that license plates are normalized.
        /// </summary>
        [Fact]
        public void ConstructorNormalizesLicensePlate()
        {
            var plate = new LicensePlate(" 1234abc ");

            plate.Value.Should().Be("1234ABC");
        }

        /// <summary>
        /// Verifies that malformed license plates are rejected.
        /// </summary>
        /// <param name="value">Malformed license plate.</param>
        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("1234567890123456")]
        public void ConstructorRejectsMalformedLicensePlate(string value)
        {
            var action = () => new LicensePlate(value);

            action.Should()
                .Throw<VehicleDomainException>()
                .Which.Error.Should()
                .Be(VehicleDomainError.InvalidLicensePlate);
        }
    }
}
