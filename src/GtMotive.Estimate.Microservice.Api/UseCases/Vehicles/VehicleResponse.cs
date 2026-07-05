using System;
using System.ComponentModel.DataAnnotations;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Vehicles
{
    /// <summary>
    /// HTTP representation of a fleet vehicle.
    /// </summary>
    public sealed class VehicleResponse
    {
        /// <summary>Gets or sets the vehicle identifier.</summary>
        [Required]
        public Guid Id { get; set; }

        /// <summary>Gets or sets the vehicle identification number.</summary>
        [Required]
        public string Vin { get; set; }

        /// <summary>Gets or sets the license plate.</summary>
        [Required]
        public string LicensePlate { get; set; }

        /// <summary>Gets or sets the model.</summary>
        [Required]
        public string Model { get; set; }

        /// <summary>Gets or sets the manufacture date.</summary>
        [Required]
        public DateOnly ManufactureDate { get; set; }

        /// <summary>Gets or sets a value indicating whether the vehicle is available.</summary>
        [Required]
        public bool Available { get; set; }
    }
}
