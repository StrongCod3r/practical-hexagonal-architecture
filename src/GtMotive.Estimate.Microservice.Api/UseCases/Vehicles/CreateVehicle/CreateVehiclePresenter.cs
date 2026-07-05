using System;
using AutoMapper;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.CreateVehicle;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.CreateVehicle
{
    /// <summary>
    /// Presents create-vehicle results.
    /// </summary>
    public sealed class CreateVehiclePresenter(
        IMapper mapper,
        IHttpContextAccessor httpContextAccessor)
        : IWebApiPresenter, ICreateVehicleOutputPort
    {
        /// <inheritdoc />
        public IActionResult ActionResult { get; private set; }

        /// <summary>Presents the use-case result.</summary>
        /// <param name="result">Use-case result.</param>
        public void StandardHandle(UseCaseResult<VehicleOutput> result)
        {
            ArgumentNullException.ThrowIfNull(result);

            ActionResult = result.IsSuccess
                ? new CreatedAtRouteResult(
                    "GetAvailableVehicles",
                    routeValues: null,
                    mapper.Map<VehicleResponse>(result.Value))
                : VehicleProblemDetailsFactory.Create(result, httpContextAccessor.HttpContext);
        }
    }
}
