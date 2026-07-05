using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.Rentvehicle
{
    /// <summary>
    /// HTTP request for renting a vehicle.
    /// </summary>
    public sealed class RentVehicleRequest : IRequest<IWebApiPresenter>
    {
        /// <summary>Gets or sets the vehicle route identifier.</summary>
        [JsonIgnore]
        public Guid VehicleId { get; set; }

        /// <summary>Gets or sets the customer renting the vehicle.</summary>
        [Required]
        public Guid? CustomerId { get; set; }
    }
}
