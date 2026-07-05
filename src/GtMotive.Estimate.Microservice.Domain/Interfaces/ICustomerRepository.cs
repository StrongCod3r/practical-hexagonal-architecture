using System.Collections.Generic;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Customers;

namespace GtMotive.Estimate.Microservice.Domain.Interfaces
{
    /// <summary>
    /// Customer repository.
    /// </summary>
    public interface ICustomerRepository
    {
        /// <summary>
        /// Adds a customer to the current unit of work.
        /// </summary>
        /// <param name="customer">Customer to add.</param>
        /// <returns>Persistence result.</returns>
        Task<CustomerPersistenceResult> AddAsync(Customer customer);

        /// <summary>
        /// Checks whether a customer exists.
        /// </summary>
        /// <param name="customerId">Customer identifier.</param>
        /// <returns><see langword="true"/> when the customer exists.</returns>
        Task<bool> ExistsAsync(CustomerId customerId);

        /// <summary>
        /// Get all customers.
        /// </summary>
        /// <returns>A collection of customers.</returns>
        Task<IEnumerable<Customer>> GetAllAsync();
    }
}
