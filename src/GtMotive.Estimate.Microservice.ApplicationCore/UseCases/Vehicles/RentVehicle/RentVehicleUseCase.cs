using System;
using System.Threading.Tasks;
using AutoMapper;
using GtMotive.Estimate.Microservice.Domain.Customers;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.RentVehicle
{
    /// <summary>
    /// Coordinates vehicle rentals.
    /// </summary>
    /// <param name="repository">Vehicle persistence port.</param>
    /// <param name="customerRepository">Customer persistence port.</param>
    /// <param name="unitOfWork">Unit of work.</param>
    /// <param name="timeProvider">Current-time provider.</param>
    /// <param name="appLogger">Application logger.</param>
    /// <param name="outputPort">Vehicle rental output port.</param>
    /// <param name="mapper">Application mapper.</param>
    internal sealed class RentVehicleUseCase(
        IVehicleRepository repository,
        ICustomerRepository customerRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider,
        IAppLogger<RentVehicleUseCase> appLogger,
        IRentVehicleOutputPort outputPort,
        IMapper mapper) : IUseCase<RentVehicleInput>
    {
        /// <inheritdoc />
        public async Task Execute(RentVehicleInput input)
        {
            ArgumentNullException.ThrowIfNull(input);
            appLogger.LogDebug(
                "Renting vehicle. Vehicle: {VehicleId}, Customer: {CustomerId}",
                input.VehicleId,
                input.CustomerId);

            try
            {
                var vehicleId = new VehicleId(input.VehicleId);
                var customerId = new CustomerId(input.CustomerId);
                var vehicle = await repository.GetById(vehicleId).ConfigureAwait(false);
                if (vehicle is null)
                {
                    appLogger.LogWarning(
                        "Vehicle rental rejected because vehicle was not found. Vehicle: {VehicleId}",
                        input.VehicleId);
                    outputPort.StandardHandle(
                        UseCaseResults.Failure<VehicleOutput>(
                            VehicleUseCaseError.VehicleNotFound,
                            $"Vehicle '{input.VehicleId}' was not found."));
                    return;
                }

                if (!await customerRepository.ExistsAsync(customerId).ConfigureAwait(false))
                {
                    appLogger.LogWarning(
                        "Vehicle rental rejected because customer was not found. Customer: {CustomerId}",
                        input.CustomerId);
                    outputPort.StandardHandle(
                        UseCaseResults.Failure<VehicleOutput>(
                            VehicleUseCaseError.CustomerNotFound,
                            $"Customer '{input.CustomerId}' was not found."));
                    return;
                }

                if (await repository.HasActiveRental(customerId).ConfigureAwait(false))
                {
                    appLogger.LogWarning(
                        "Vehicle rental rejected because customer already has a rental. Customer: {CustomerId}",
                        input.CustomerId);
                    outputPort.StandardHandle(
                        UseCaseResults.Failure<VehicleOutput>(
                            VehicleUseCaseError.CustomerAlreadyHasRental,
                            $"Customer '{input.CustomerId}' already has an active rental."));
                    return;
                }

                vehicle.Rent(RentalId.New(), customerId, timeProvider.GetUtcNow());
                var persistenceResult = await repository.TryRent(vehicle).ConfigureAwait(false);
                if (persistenceResult == VehiclePersistenceResult.Success)
                {
                    await unitOfWork.Save().ConfigureAwait(false);
                    appLogger.LogInformation(
                        "Vehicle rented. Vehicle: {VehicleId}, Customer: {CustomerId}",
                        input.VehicleId,
                        input.CustomerId);
                    outputPort.StandardHandle(
                        UseCaseResults.Success(mapper.Map<VehicleOutput>(vehicle)));
                    return;
                }

                if (persistenceResult == VehiclePersistenceResult.CustomerAlreadyHasRental)
                {
                    appLogger.LogWarning(
                        "Concurrent rental rejected because customer already has a rental. Customer: {CustomerId}",
                        input.CustomerId);
                    outputPort.StandardHandle(
                        UseCaseResults.Failure<VehicleOutput>(
                            VehicleUseCaseError.CustomerAlreadyHasRental,
                            $"Customer '{input.CustomerId}' already has an active rental."));
                    return;
                }

                appLogger.LogWarning(
                    "Concurrent rental rejected because vehicle state changed. Vehicle: {VehicleId}",
                    input.VehicleId);
                outputPort.StandardHandle(
                    UseCaseResults.Failure<VehicleOutput>(
                        VehicleUseCaseError.VehicleStateChanged,
                        "The vehicle is no longer available."));
            }
            catch (VehicleDomainException exception)
            {
                var error = exception.Error == VehicleDomainError.VehicleAlreadyRented
                    ? VehicleUseCaseError.VehicleAlreadyRented
                    : VehicleUseCaseError.InvalidRequest;
                appLogger.LogWarning(
                    "Vehicle rental domain validation failed. Error: {DomainError}, Message: {Message}",
                    exception.Error,
                    exception.Message);
                outputPort.StandardHandle(
                    UseCaseResults.Failure<VehicleOutput>(error, exception.Message));
            }
            catch (CustomerDomainException exception)
            {
                appLogger.LogWarning(
                    "Vehicle rental customer validation failed. Error: {DomainError}, Message: {Message}",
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
