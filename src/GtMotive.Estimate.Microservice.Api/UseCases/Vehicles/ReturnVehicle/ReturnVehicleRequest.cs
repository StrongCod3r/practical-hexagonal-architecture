using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.ReturnVehicle
{
    /// <summary>
    /// HTTP request for returning a vehicle.
    /// </summary>
    public sealed class ReturnVehicleRequest : IRequest<IWebApiPresenter>
    {
        /// <summary>Gets or sets the vehicle route identifier.</summary>
        [JsonIgnore]
        public Guid VehicleId { get; set; }

        /// <summary>Gets or sets the customer returning the vehicle.</summary>
        [Required]
        public Guid? CustomerId { get; set; }
    }
}
