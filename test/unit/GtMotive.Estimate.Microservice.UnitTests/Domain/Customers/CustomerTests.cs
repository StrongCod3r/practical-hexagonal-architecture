using FluentAssertions;
using GtMotive.Estimate.Microservice.Domain.Customers;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.Domain.Customers
{
    /// <summary>
    /// Unit tests for the <see cref="Customer"/> aggregate.
    /// </summary>
    public sealed class CustomerTests
    {
        /// <summary>
        /// Verifies that validated customer values are preserved by the aggregate.
        /// </summary>
        [Fact]
        public void CreatePreservesValidatedCustomerValues()
        {
            var id = CustomerId.New();
            var name = new CustomerName("  Ada Lovelace  ");
            var document = new CustomerDocument(
                " 12345678a ",
                CustomerDocumentType.Dni);

            var customer = Customer.Create(id, name, document);

            customer.Id.Should().Be(id);
            customer.Name.Value.Should().Be("Ada Lovelace");
            customer.Document.Value.Should().Be("12345678A");
            customer.Document.Type.Should().Be(CustomerDocumentType.Dni);
        }
    }
}
