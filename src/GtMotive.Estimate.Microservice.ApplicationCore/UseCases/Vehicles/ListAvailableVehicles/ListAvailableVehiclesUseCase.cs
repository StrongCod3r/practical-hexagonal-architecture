using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.ListAvailableVehicles
{
    /// <summary>
    /// Queries all available fleet vehicles.
    /// </summary>
    /// <param name="repository">Vehicle persistence port.</param>
    /// <param name="appLogger">Application logger.</param>
    /// <param name="outputPort">Available-vehicles output port.</param>
    /// <param name="mapper">Application mapper.</param>
    internal sealed class ListAvailableVehiclesUseCase(
        IVehicleRepository repository,
        IAppLogger<ListAvailableVehiclesUseCase> appLogger,
        IListAvailableVehiclesOutputPort outputPort,
        IMapper mapper)
        : IUseCase<ListAvailableVehiclesInput>
    {
        /// <inheritdoc />
        public async Task Execute(ListAvailableVehiclesInput input)
        {
            ArgumentNullException.ThrowIfNull(input);
            appLogger.LogDebug("Listing all available vehicles.");

            var vehicles = await repository.ListAvailable().ConfigureAwait(false);
            var ordered = vehicles
                .OrderBy(vehicle => vehicle.LincesePlate.Value, StringComparer.Ordinal)
                .ThenBy(vehicle => vehicle.Id.Value)
                .ToArray();
            var items = mapper.Map<VehicleOutput[]>(ordered);

            appLogger.LogInformation(
                "Available vehicles listed. Count: {VehicleCount}",
                items.Length);
            outputPort.StandardHandle(
                UseCaseResults.Success<IReadOnlyCollection<VehicleOutput>>(items));
        }
    }
}
