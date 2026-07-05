using System;

namespace GtMotive.Estimate.Microservice.Domain.Customers
{
    /// <summary>
    /// Vehicle identifier.
    /// </summary>
    public sealed record class CustomerId
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerId"/> class.
        /// </summary>
        /// <param name="value">Identifier value.</param>
        public CustomerId(Guid value)
        {
            if (value == Guid.Empty)
            {
                throw new CustomerDomainException(
                    CustomerDomainError.InvalidCustomerId,
                    "Customer identifier cannot be empty.");
            }

            Value = value;
        }

        /// <summary>
        /// Gets the identifier value.
        /// </summary>
        public Guid Value { get; }

        /// <summary>
        /// Creates a new customer identifier.
        /// </summary>
        /// <returns>A new customer identifier.</returns>
        public static CustomerId New() => new(Guid.NewGuid());

        /// <inheritdoc />
        public override string ToString() => Value.ToString();
    }
}
