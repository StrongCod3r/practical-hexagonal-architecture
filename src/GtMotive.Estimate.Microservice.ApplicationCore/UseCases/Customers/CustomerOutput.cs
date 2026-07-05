using System;
using GtMotive.Estimate.Microservice.Domain.Customers;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers
{
    /// <summary>
    /// Customer data returned by application use cases.
    /// </summary>
    /// <param name="Id">Identifier.</param>
    /// <param name="Name">Full name.</param>
    /// <param name="DocumentId">document identifier.</param>
    /// <param name="DocumentType">document type.</param>
    public sealed record CustomerOutput(
        Guid Id,
        string Name,
        string DocumentId,
        CustomerDocumentType DocumentType);
}
