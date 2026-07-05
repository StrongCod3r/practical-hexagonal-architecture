namespace GtMotive.Estimate.Microservice.Domain.Customers
{
    /// <summary>
    /// Results produced while persisting a customer.
    /// </summary>
    public enum CustomerPersistenceResult
    {
        /// <summary>The customer was persisted.</summary>
        Success,

        /// <summary>The customer document is already registered.</summary>
        CustomerDocumentAlreadyExists,
    }
}
