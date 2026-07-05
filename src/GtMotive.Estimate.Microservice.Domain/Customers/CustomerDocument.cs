namespace GtMotive.Estimate.Microservice.Domain.Customers
{
    /// <summary>
    /// Represent customer document.
    /// </summary>
    public sealed record CustomerDocument
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerDocument"/> class.
        /// </summary>
        /// <param name="value">document value.</param>
        /// <param name="type">document type.</param>
        public CustomerDocument(string value, CustomerDocumentType type)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new CustomerDomainException(
                  CustomerDomainError.InvalidCustomerDocument,
                  "Customer document cannot be empty.");
            }

            Value = value.Trim().ToUpperInvariant();
            Type = type;
        }

        /// <summary>
        /// Gets the document value.
        /// </summary>
        public string Value { get; }

        /// <summary>
        /// Gets the document type.
        /// </summary>
        public CustomerDocumentType Type { get; }
    }
}
