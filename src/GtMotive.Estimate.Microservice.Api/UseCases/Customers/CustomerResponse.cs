using System;
using System.ComponentModel.DataAnnotations;
using GtMotive.Estimate.Microservice.Domain.Customers;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Customers
{
    /// <summary>
    /// HTTP representation of a customer.
    /// </summary>
    public sealed class CustomerResponse
    {
        /// <summary>Gets or sets the customer identifier.</summary>
        [Required]
        public Guid Id { get; set; }

        /// <summary>Gets or sets the customer name.</summary>
        [Required]
        public string Name { get; set; }

        /// <summary>Gets or sets the document identifier.</summary>
        [Required]
        public string DocumentId { get; set; }

        /// <summary>Gets or sets the document type.</summary>
        [Required]
        public CustomerDocumentType DocumentType { get; set; }
    }
}
