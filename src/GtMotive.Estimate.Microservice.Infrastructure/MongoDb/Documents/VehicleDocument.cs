using System;
using MongoDB.Bson.Serialization.Attributes;

namespace GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Documents
{
    /// <summary>
    /// MongoDB representation of a vehicle.
    /// </summary>
    public sealed class VehicleDocument
    {
        /// <summary>Gets or sets the vehicle identifier.</summary>
        [BsonId]
        public string Id { get; set; }

        /// <summary>Gets or sets the VIN.</summary>
        [BsonElement("vin")]
        public string Vin { get; set; }

        /// <summary>Gets or sets the license plate.</summary>
        [BsonElement("licensePlate")]
        public string LicensePlate { get; set; }

        /// <summary>Gets or sets the model.</summary>
        [BsonElement("model")]
        public string Model { get; set; }

        /// <summary>Gets or sets the manufacture date.</summary>
        [BsonElement("manufactureDate")]
        public DateTime ManufactureDate { get; set; }

        /// <summary>Gets or sets the active rental.</summary>
        [BsonElement("currentRental")]
        public ActiveRentalDocument CurrentRental { get; set; }
    }
}
