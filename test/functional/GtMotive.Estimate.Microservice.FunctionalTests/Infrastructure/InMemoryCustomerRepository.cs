using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Customers;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.FunctionalTests.Infrastructure
{
    internal sealed class InMemoryCustomerRepository : ICustomerRepository
    {
#pragma warning disable IDE0028 // Collection expressions conflict with the configured StyleCop version.
        private readonly List<Customer> _customers = new();
#pragma warning restore IDE0028

        public Task<CustomerPersistenceResult> AddAsync(Customer customer)
        {
            ArgumentNullException.ThrowIfNull(customer);

            if (_customers.Exists(
                item => item.Document.Type == customer.Document.Type
                    && string.Equals(
                        item.Document.Value,
                        customer.Document.Value,
                        StringComparison.OrdinalIgnoreCase)))
            {
                return Task.FromResult(
                    CustomerPersistenceResult.CustomerDocumentAlreadyExists);
            }

            _customers.Add(customer);
            return Task.FromResult(CustomerPersistenceResult.Success);
        }

        public Task<bool> ExistsAsync(CustomerId customerId)
        {
            ArgumentNullException.ThrowIfNull(customerId);
            return Task.FromResult(
                _customers.Exists(customer => customer.Id == customerId));
        }

        public Task<IEnumerable<Customer>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Customer>>(_customers);
        }
    }
}
