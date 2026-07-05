namespace GtMotive.Estimate.Microservice.Domain.Customers
{
    /// <summary>
    /// Identifies customer domain rule violations.
    /// </summary>
    public enum CustomerDomainError
    {
        /// <summary>No specific error was supplied.</summary>
        Unknown,

        /// <summary>The customer identifier is invalid.</summary>
        InvalidCustomerId,

        /// <summary>The customer name is invalid.</summary>
        InvalidCustomerName,

        /// <summary>The customer document is invalid.</summary>
        InvalidCustomerDocument,

        /// <summary>The customer document is already registered.</summary>
        CustomerDocumentAlreadyExists,
    }
}
