using GtMotive.Estimate.Microservice.Domain.Customers;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers
{
    /// <summary>
    /// Creates customer use-case results.
    /// </summary>
    public static class CustomerUseCaseResults
    {
        /// <summary>Creates a successful result.</summary>
        /// <typeparam name="T">Success payload type.</typeparam>
        /// <param name="value">Success payload.</param>
        /// <returns>Successful result.</returns>
        public static CustomerUseCaseResult<T> Success<T>(T value)
        {
            return new CustomerUseCaseResult<T>(value);
        }

        /// <summary>Creates a failed result.</summary>
        /// <typeparam name="T">Success payload type.</typeparam>
        /// <param name="error">Customer error.</param>
        /// <param name="message">Failure description.</param>
        /// <returns>Failed result.</returns>
        public static CustomerUseCaseResult<T> Failure<T>(
            CustomerDomainError error,
            string message)
        {
            return new CustomerUseCaseResult<T>(error, message);
        }
    }
}
