namespace GtMotive.Estimate.Microservice.Domain.Customers
{
    /// <summary>
    /// CustomerName.
    /// </summary>
    public sealed record CustomerName
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerName"/> class.
        /// </summary>
        /// <param name="value">full name.</param>
        public CustomerName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new CustomerDomainException(
                    CustomerDomainError.InvalidCustomerName,
                    "Customer name cannot be empty.");
            }

            Value = value.Trim();
        }

        /// <summary>
        /// Gets the name.
        /// </summary>
        public string Value { get; }
    }
}
