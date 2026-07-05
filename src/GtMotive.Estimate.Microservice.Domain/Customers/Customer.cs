namespace GtMotive.Estimate.Microservice.Domain.Customers
{
    /// <summary>
    /// Customer.
    /// </summary>
    public sealed class Customer
    {
        private Customer(
           CustomerId id,
           CustomerName name,
           CustomerDocument document)
        {
            Id = id;
            Name = name;
            Document = document;
        }

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        public CustomerId Id { get; }

        /// <summary>
        /// Gets the name.
        /// </summary>
        public CustomerName Name { get; private set; }

        /// <summary>
        /// Gets the customer document.
        /// </summary>
        public CustomerDocument Document { get; private set; }

        /// <summary>
        /// Create customer.
        /// </summary>
        /// <param name="id">Identifier.</param>
        /// <param name="name">Full name.</param>
        /// <param name="document">Document identifier.</param>
        /// <returns>Customer.</returns>
        public static Customer Create(
           CustomerId id,
           CustomerName name,
           CustomerDocument document)
        {
            return new Customer(
                id,
                name,
                document);
        }
    }
}
