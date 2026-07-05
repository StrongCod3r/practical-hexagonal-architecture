using System;
using System.ComponentModel.DataAnnotations;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.CreateVehicle
{
    /// <summary>
    /// HTTP request for adding a vehicle to the fleet.
    /// </summary>
    public sealed class CreateVehicleRequest : IRequest<IWebApiPresenter>
    {
        /// <summary>Gets or sets the vehicle identification number.</summary>
        [Required]
        public string Vin { get; set; }

        /// <summary>Gets or sets the license plate.</summary>
        [Required]
        public string LicensePlate { get; set; }

        /// <summary>Gets or sets the vehicle model.</summary>
        [Required]
        public string Model { get; set; }

        /// <summary>Gets or sets the manufacture date.</summary>
        [Required]
        public DateOnly? ManufactureDate { get; set; }
    }
}
