using GtMotive.Estimate.Microservice.Domain.Customers;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers.CreateCustomer
{
    /// <summary>
    /// Input message for creating a customer.
    /// </summary>
    /// <param name="Name">Customer full name.</param>
    /// <param name="Document">Customer document value.</param>
    /// <param name="DocumentType">Customer document type.</param>
    public sealed record CreateCustomerInput(
        string Name,
        string Document,
        CustomerDocumentType DocumentType) : IUseCaseInput;
}
