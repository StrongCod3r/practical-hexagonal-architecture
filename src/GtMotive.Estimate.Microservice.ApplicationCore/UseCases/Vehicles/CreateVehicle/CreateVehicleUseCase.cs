using System;
using System.Threading.Tasks;
using AutoMapper;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using VehicleAggregate = GtMotive.Estimate.Microservice.Domain.Vehicles.Vehicle;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.CreateVehicle
{
    /// <summary>
    /// Create vehicle.
    /// </summary>
    /// <summary>
    /// Creates and persists fleet vehicles.
    /// </summary>
    /// <param name="repository">Vehicle persistence port.</param>
    /// <param name="unitOfWork">Unit of work.</param>
    /// <param name="timeProvider">Current-time provider.</param>
    /// <param name="appLogger">Application logger.</param>
    /// <param name="outputPort">Vehicle creation output port.</param>
    /// <param name="mapper">Application mapper.</param>
    internal sealed class CreateVehicleUseCase(
        IVehicleRepository repository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider,
        IAppLogger<CreateVehicleUseCase> appLogger,
        ICreateVehicleOutputPort outputPort,
        IMapper mapper) : IUseCase<CreateVehicleInput>
    {
        /// <inheritdoc />
        public async Task Execute(CreateVehicleInput input)
        {
            ArgumentNullException.ThrowIfNull(input);
            appLogger.LogDebug(
                "Creating vehicle. VIN: {Vin}, License plate: {LicensePlate}",
                input.Vin,
                input.LicensePlate);

            try
            {
                var vehicle = VehicleAggregate.Create(
                    VehicleId.New(),
                    new Vin(input.Vin),
                    new LicensePlate(input.LicensePlate),
                    input.Model,
                    new ManufactureDate(input.ManufactureDate),
                    DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime));

                var persistenceResult = await repository.Add(vehicle).ConfigureAwait(false);
                if (persistenceResult == VehiclePersistenceResult.Success)
                {
                    await unitOfWork.Save().ConfigureAwait(false);
                    appLogger.LogInformation(
                        "Vehicle created. Vehicle: {VehicleId}",
                        vehicle.Id.Value);
                    outputPort.StandardHandle(
                        UseCaseResults.Success(mapper.Map<VehicleOutput>(vehicle)));
                    return;
                }

                if (persistenceResult == VehiclePersistenceResult.VinAlreadyExists)
                {
                    appLogger.LogWarning(
                        "Vehicle creation rejected because VIN already exists. VIN: {Vin}",
                        vehicle.Vin.Value);
                    outputPort.StandardHandle(
                        UseCaseResults.Failure<VehicleOutput>(
                            VehicleUseCaseError.VinAlreadyExists,
                            $"VIN '{vehicle.Vin}' is already registered."));
                    return;
                }

                if (persistenceResult == VehiclePersistenceResult.LicensePlateAlreadyExists)
                {
                    appLogger.LogWarning(
                        "Vehicle creation rejected because license plate already exists. License plate: {LicensePlate}",
                        vehicle.LincesePlate.Value);
                    outputPort.StandardHandle(
                        UseCaseResults.Failure<VehicleOutput>(
                            VehicleUseCaseError.LicensePlateAlreadyExists,
                            $"License plate '{vehicle.LincesePlate}' is already registered."));
                    return;
                }

                appLogger.LogWarning(
                    "Vehicle creation persistence failed. Result: {PersistenceResult}",
                    persistenceResult);
                outputPort.StandardHandle(
                    UseCaseResults.Failure<VehicleOutput>(
                        VehicleUseCaseError.VehicleStateChanged,
                        "The vehicle could not be persisted."));
            }
            catch (VehicleDomainException exception)
            {
                appLogger.LogWarning(
                    "Vehicle creation validation failed. Error: {DomainError}, Message: {Message}",
                    exception.Error,
                    exception.Message);
                outputPort.StandardHandle(
                    UseCaseResults.Failure<VehicleOutput>(
                        VehicleUseCaseError.InvalidRequest,
                        exception.Message));
            }
        }
    }
}
