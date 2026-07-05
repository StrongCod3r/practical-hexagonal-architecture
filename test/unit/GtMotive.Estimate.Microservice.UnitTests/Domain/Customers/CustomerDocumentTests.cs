using FluentAssertions;
using GtMotive.Estimate.Microservice.Domain.Customers;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.Domain.Customers
{
    /// <summary>
    /// Unit tests for <see cref="CustomerDocument"/>.
    /// </summary>
    public sealed class CustomerDocumentTests
    {
        /// <summary>
        /// Verifies that document identifiers are normalized.
        /// </summary>
        [Fact]
        public void ConstructorNormalizesDocumentIdentifier()
        {
            var document = new CustomerDocument(
                " x1234567l ",
                CustomerDocumentType.Nie);

            document.Value.Should().Be("X1234567L");
        }

        /// <summary>
        /// Verifies that missing document identifiers are rejected.
        /// </summary>
        /// <param name="value">Invalid document value.</param>
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void ConstructorRejectsMissingDocument(string value)
        {
            var action = () => new CustomerDocument(
                value,
                CustomerDocumentType.Dni);

            action.Should()
                .Throw<CustomerDomainException>()
                .Which.Error.Should()
                .Be(CustomerDomainError.InvalidCustomerDocument);
        }
    }
}
