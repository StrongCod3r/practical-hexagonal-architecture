using System;
using GtMotive.Estimate.Microservice.Domain.Customers;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers
{
    /// <summary>
    /// Represents the typed outcome of a customer use case.
    /// </summary>
    /// <typeparam name="T">Success payload type.</typeparam>
    public sealed class CustomerUseCaseResult<T> : IUseCaseOutput
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerUseCaseResult{T}"/> class
        /// with a successful result.
        /// </summary>
        /// <param name="value">Success payload.</param>
        internal CustomerUseCaseResult(T value)
        {
            IsSuccess = true;
            Value = value;
            Error = CustomerDomainError.Unknown;
            Message = string.Empty;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerUseCaseResult{T}"/> class
        /// with a failed result.
        /// </summary>
        /// <param name="error">Customer error.</param>
        /// <param name="message">Failure description.</param>
        internal CustomerUseCaseResult(CustomerDomainError error, string message)
        {
            if (error == CustomerDomainError.Unknown)
            {
                throw new ArgumentOutOfRangeException(nameof(error));
            }

            IsSuccess = false;
            Value = default;
            Error = error;
            Message = message;
        }

        /// <summary>Gets a value indicating whether the operation succeeded.</summary>
        public bool IsSuccess { get; }

        /// <summary>Gets the success payload.</summary>
        public T Value { get; }

        /// <summary>Gets the customer error.</summary>
        public CustomerDomainError Error { get; }

        /// <summary>Gets the failure description.</summary>
        public string Message { get; }
    }
}
