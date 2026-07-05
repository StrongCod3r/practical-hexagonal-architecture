using System;
using System.Collections.Generic;
using AutoMapper;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.ListAvailableVehicles;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.ListAvailableVehicles
{
    /// <summary>
    /// Presents available-vehicle query results.
    /// </summary>
    public sealed class ListAvailableVehiclesPresenter(
        IMapper mapper,
        IHttpContextAccessor httpContextAccessor)
        : IWebApiPresenter, IListAvailableVehiclesOutputPort
    {
        /// <inheritdoc />
        public IActionResult ActionResult { get; private set; }

        /// <summary>Presents the use-case result.</summary>
        /// <param name="result">Use-case result.</param>
        public void StandardHandle(UseCaseResult<IReadOnlyCollection<VehicleOutput>> result)
        {
            ArgumentNullException.ThrowIfNull(result);

            ActionResult = result.IsSuccess
                ? new OkObjectResult(
                    mapper.Map<IReadOnlyCollection<VehicleResponse>>(result.Value))
                : VehicleProblemDetailsFactory.Create(result, httpContextAccessor.HttpContext);
        }
    }
}
