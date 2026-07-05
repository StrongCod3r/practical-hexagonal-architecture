using System;

namespace GtMotive.Estimate.Microservice.Domain.Customers
{
    /// <summary>
    /// Represents a customer domain rule violation.
    /// </summary>
    public sealed class CustomerDomainException : DomainException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerDomainException"/> class.
        /// </summary>
        public CustomerDomainException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerDomainException"/> class.
        /// </summary>
        /// <param name="message">Error description.</param>
        public CustomerDomainException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerDomainException"/> class.
        /// </summary>
        /// <param name="message">Error description.</param>
        /// <param name="innerException">Exception that caused this error.</param>
        public CustomerDomainException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerDomainException"/> class.
        /// </summary>
        /// <param name="error">Domain error.</param>
        /// <param name="message">Error description.</param>
        public CustomerDomainException(CustomerDomainError error, string message)
            : base(message)
        {
            Error = error;
        }

        /// <summary>
        /// Gets the domain error.
        /// </summary>
        public CustomerDomainError Error { get; }
    }
}
