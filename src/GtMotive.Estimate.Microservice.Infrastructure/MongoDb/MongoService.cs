using System;
using GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace GtMotive.Estimate.Microservice.Infrastructure.MongoDb
{
    public class MongoService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MongoService"/> class.
        /// </summary>
        /// <param name="options">MongoDB settings.</param>
        public MongoService(IOptions<MongoDbSettings> options)
        {
            ArgumentNullException.ThrowIfNull(options);

            if (string.IsNullOrWhiteSpace(options.Value.ConnectionString))
            {
                throw new InvalidOperationException("MongoDb:ConnectionString is required.");
            }

            if (string.IsNullOrWhiteSpace(options.Value.MongoDbDatabaseName))
            {
                throw new InvalidOperationException("MongoDb:MongoDbDatabaseName is required.");
            }

            MongoClient = new MongoClient(options.Value.ConnectionString);
            Database = MongoClient.GetDatabase(options.Value.MongoDbDatabaseName);
        }

        /// <summary>Gets the MongoDB client.</summary>
        public MongoClient MongoClient { get; }

        /// <summary>Gets the configured MongoDB database.</summary>
        public IMongoDatabase Database { get; }
    }
}
