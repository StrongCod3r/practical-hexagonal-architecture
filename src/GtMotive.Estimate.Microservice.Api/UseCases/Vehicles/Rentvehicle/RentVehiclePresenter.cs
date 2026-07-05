using System;
using AutoMapper;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.RentVehicle;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.Rentvehicle
{
    /// <summary>
    /// Presents rent-vehicle results.
    /// </summary>
    public sealed class RentVehiclePresenter(
        IMapper mapper,
        IHttpContextAccessor httpContextAccessor)
        : IWebApiPresenter, IRentVehicleOutputPort
    {
        /// <inheritdoc />
        public IActionResult ActionResult { get; private set; }

        /// <summary>Presents the use-case result.</summary>
        /// <param name="result">Use-case result.</param>
        public void StandardHandle(UseCaseResult<VehicleOutput> result)
        {
            ArgumentNullException.ThrowIfNull(result);

            var response = result.IsSuccess
                ? mapper.Map<VehicleResponse>(result.Value)
                : null;
            ActionResult = result.IsSuccess
                ? new CreatedAtRouteResult(
                    "RentVehicle",
                    new { vehicleId = response.Id },
                    response)
                : VehicleProblemDetailsFactory.Create(result, httpContextAccessor.HttpContext);
        }
    }
}
