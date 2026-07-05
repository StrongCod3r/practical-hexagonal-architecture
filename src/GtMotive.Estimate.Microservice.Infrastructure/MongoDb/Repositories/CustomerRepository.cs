using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Customers;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using MongoDB.Bson;
using MongoDB.Driver;
using CustomerDocument = GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Documents.CustomerDocument;
using DomainCustomerDocument = GtMotive.Estimate.Microservice.Domain.Customers.CustomerDocument;

namespace GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Repositories
{
    internal sealed class CustomerRepository : ICustomerRepository
    {
        private readonly IMongoCollection<CustomerDocument> _customers;

        public CustomerRepository(MongoService mongoService)
        {
            ArgumentNullException.ThrowIfNull(mongoService);
            _customers = mongoService.Database.GetCollection<CustomerDocument>("customers");
        }

        public async Task<CustomerPersistenceResult> AddAsync(Customer customer)
        {
            ArgumentNullException.ThrowIfNull(customer);

            var documentFilter =
                Builders<CustomerDocument>.Filter.Eq(
                    item => item.DocumentType,
                    customer.Document.Type)
                & Builders<CustomerDocument>.Filter.Regex(
                    item => item.DocumentId,
                    new BsonRegularExpression(
                        $"^{Regex.Escape(customer.Document.Value)}$",
                        "i"));
            if (await _customers.Find(documentFilter).AnyAsync().ConfigureAwait(false))
            {
                return CustomerPersistenceResult.CustomerDocumentAlreadyExists;
            }

            try
            {
                await _customers.InsertOneAsync(
                    new CustomerDocument
                    {
                        Id = customer.Id.Value.ToString(),
                        Name = customer.Name.Value,
                        DocumentId = customer.Document.Value,
                        DocumentType = customer.Document.Type,
                        DocumentKey = string.Concat(
                            customer.Document.Type,
                            ":",
                            customer.Document.Value),
                    }).ConfigureAwait(false);
                return CustomerPersistenceResult.Success;
            }
            catch (MongoWriteException exception)
                when (exception.WriteError?.Category == ServerErrorCategory.DuplicateKey)
            {
                return CustomerPersistenceResult.CustomerDocumentAlreadyExists;
            }
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            var documents = await _customers
                .Find(Builders<CustomerDocument>.Filter.Empty)
                .SortBy(customer => customer.Name)
                .ThenBy(customer => customer.Id)
                .ToListAsync()
                .ConfigureAwait(false);

            return documents.ConvertAll(
                document => Customer.Create(
                    new CustomerId(Guid.Parse(document.Id)),
                    new CustomerName(document.Name),
                    new DomainCustomerDocument(
                        document.DocumentId,
                        document.DocumentType)));
        }

        public async Task<bool> ExistsAsync(CustomerId customerId)
        {
            ArgumentNullException.ThrowIfNull(customerId);

            return await _customers
                .Find(customer => customer.Id == customerId.Value.ToString())
                .AnyAsync()
                .ConfigureAwait(false);
        }
    }
}
