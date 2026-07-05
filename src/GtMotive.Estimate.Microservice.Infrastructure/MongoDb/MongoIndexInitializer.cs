using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace GtMotive.Estimate.Microservice.Infrastructure.MongoDb
{
    /// <summary>
    /// Creates the indexes that protect vehicle business invariants.
    /// </summary>
    public sealed class MongoIndexInitializer
    {
        /// <summary>VIN unique index name.</summary>
        public const string VinIndexName = "ux_vehicles_vin";

        /// <summary>License plate unique index name.</summary>
        public const string LicensePlateIndexName = "ux_vehicles_licensePlate";

        /// <summary>Active renter unique index name.</summary>
        public const string ActivePersonIndexName = "ux_vehicles_active_person";

        /// <summary>Available vehicle query index name.</summary>
        public const string AvailableIndexName = "ix_vehicles_available";

        /// <summary>Customer document unique index name.</summary>
        public const string CustomerDocumentIndexName = "ux_customers_document";

        private readonly IMongoCollection<VehicleDocument> _vehicles;
        private readonly IMongoCollection<CustomerDocument> _customers;

        /// <summary>
        /// Initializes a new instance of the <see cref="MongoIndexInitializer"/> class.
        /// </summary>
        /// <param name="mongoService">MongoDB service.</param>
        public MongoIndexInitializer(MongoService mongoService)
        {
            ArgumentNullException.ThrowIfNull(mongoService);
            _vehicles = mongoService.Database.GetCollection<VehicleDocument>("vehicles");
            _customers = mongoService.Database.GetCollection<CustomerDocument>("customers");
        }

        /// <summary>
        /// Creates all required indexes idempotently.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A task representing index creation.</returns>
        public Task Initialize(CancellationToken cancellationToken)
        {
            var indexes = new List<CreateIndexModel<VehicleDocument>>
            {
                new(
                    Builders<VehicleDocument>.IndexKeys.Ascending(item => item.Vin),
                    new CreateIndexOptions<VehicleDocument>
                    {
                        Name = VinIndexName,
                        Unique = true,
                    }),
                new(
                    Builders<VehicleDocument>.IndexKeys.Ascending(
                        item => item.LicensePlate),
                    new CreateIndexOptions<VehicleDocument>
                    {
                        Name = LicensePlateIndexName,
                        Unique = true,
                    }),
                new(
                    Builders<VehicleDocument>.IndexKeys.Ascending(
                        item => item.CurrentRental.PersonId),
                    new CreateIndexOptions<VehicleDocument>
                    {
                        Name = ActivePersonIndexName,
                        Unique = true,
                        PartialFilterExpression =
                            new BsonDocument(
                                "currentRental.personId",
                                new BsonDocument("$type", "string")),
                    }),
                new(
                    Builders<VehicleDocument>.IndexKeys
                        .Ascending(item => item.LicensePlate)
                        .Ascending(item => item.Id),
                    new CreateIndexOptions<VehicleDocument>
                    {
                        Name = AvailableIndexName,
                        PartialFilterExpression =
                            new BsonDocument("currentRental", BsonNull.Value),
                    }),
            };

            var customerDocumentIndex = new CreateIndexModel<CustomerDocument>(
                Builders<CustomerDocument>.IndexKeys
                    .Ascending(item => item.DocumentKey),
                new CreateIndexOptions<CustomerDocument>
                {
                    Name = CustomerDocumentIndexName,
                    Sparse = true,
                    Unique = true,
                });

            return Task.WhenAll(
                _vehicles.Indexes.CreateManyAsync(indexes, cancellationToken),
                _customers.Indexes.CreateOneAsync(
                    customerDocumentIndex,
                    cancellationToken: cancellationToken));
        }
    }
}
