using FluentAssertions;
using GtMotive.Estimate.Microservice.Domain.Customers;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.Domain.Customers
{
    /// <summary>
    /// Unit tests for <see cref="CustomerName"/>.
    /// </summary>
    public sealed class CustomerNameTests
    {
        /// <summary>
        /// Verifies that customer names are trimmed.
        /// </summary>
        [Fact]
        public void ConstructorTrimsCustomerName()
        {
            var name = new CustomerName("  Grace Hopper  ");

            name.Value.Should().Be("Grace Hopper");
        }

        /// <summary>
        /// Verifies that missing customer names are rejected.
        /// </summary>
        /// <param name="value">Invalid customer name.</param>
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void ConstructorRejectsMissingName(string value)
        {
            var action = () => new CustomerName(value);

            action.Should()
                .Throw<CustomerDomainException>()
                .Which.Error.Should()
                .Be(CustomerDomainError.InvalidCustomerName);
        }
    }
}
