using System;
using MongoDB.Bson.Serialization.Attributes;

namespace GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Documents
{
    /// <summary>
    /// MongoDB representation of an active rental.
    /// </summary>
    public sealed class ActiveRentalDocument
    {
        /// <summary>Gets or sets the rental identifier.</summary>
        [BsonElement("id")]
        public string Id { get; set; }

        /// <summary>Gets or sets the person identifier.</summary>
        [BsonElement("personId")]
        public string PersonId { get; set; }

        /// <summary>Gets or sets the rental start.</summary>
        [BsonElement("rentedAtUtc")]
        public DateTime RentedAtUtc { get; set; }
    }
}
