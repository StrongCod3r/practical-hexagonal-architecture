using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases.Vehicles;
using GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.CreateVehicle;
using GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.ListAvailableVehicles;
using GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.Rentvehicle;
using GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.ReturnVehicle;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Controllers
{
    /// <summary>
    /// Manages the vehicle fleet and its rentals.
    /// </summary>
    [ApiController]
    [AllowAnonymous]
    [Route("api/v1/vehicles")]
    public sealed class VehiclesController(
        IMediator mediator,
        IAppLogger<VehiclesController> appLogger) : ControllerBase
    {
        /// <summary>Creates a vehicle in the fleet.</summary>
        /// <param name="request">Vehicle data.</param>
        /// <returns>The presenter action result.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(VehicleResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] CreateVehicleRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            appLogger.LogDebug(
                "Entering vehicle creation. License plate: {LicensePlate}",
                request.LicensePlate);

            var presenter = await mediator.Send(request);
            return presenter.ActionResult;
        }

        /// <summary>Lists available fleet vehicles.</summary>
        /// <returns>The presenter action result.</returns>
        [HttpGet(Name = "GetAvailableVehicles")]
        [ProducesResponseType(typeof(IReadOnlyCollection<VehicleResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAvailable()
        {
            appLogger.LogDebug("Entering available vehicle list.");

            var presenter = await mediator.Send(new ListAvailableVehiclesRequest());
            return presenter.ActionResult;
        }

        /// <summary>Rents an available vehicle to a customer.</summary>
        /// <param name="vehicleId">Vehicle identifier.</param>
        /// <param name="request">Renter data.</param>
        /// <returns>The presenter action result.</returns>
        [HttpPost("{vehicleId:guid}/rentals", Name = "RentVehicle")]
        [ProducesResponseType(typeof(VehicleResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Rent(
            Guid vehicleId,
            [FromBody] RentVehicleRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            appLogger.LogDebug(
                "Entering vehicle rental. Vehicle: {VehicleId}, Customer: {CustomerId}",
                vehicleId,
                request.CustomerId);

            request.VehicleId = vehicleId;
            var presenter = await mediator.Send(request);
            return presenter.ActionResult;
        }

        /// <summary>Returns a vehicle rented by the supplied customer.</summary>
        /// <param name="vehicleId">Vehicle identifier.</param>
        /// <param name="request">Renter data.</param>
        /// <returns>The presenter action result.</returns>
        [HttpPost("{vehicleId:guid}/returns")]
        [ProducesResponseType(typeof(VehicleResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Return(
            Guid vehicleId,
            [FromBody] ReturnVehicleRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            appLogger.LogDebug(
                "Entering vehicle return. Vehicle: {VehicleId}, Customer: {CustomerId}",
                vehicleId,
                request.CustomerId);

            request.VehicleId = vehicleId;
            var presenter = await mediator.Send(request);
            return presenter.ActionResult;
        }
    }
}
