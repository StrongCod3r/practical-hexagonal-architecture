using System;
using System.Threading.Tasks;
using AutoMapper;
using GtMotive.Estimate.Microservice.Domain.Customers;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.ReturnVehicle
{
    /// <summary>
    /// Coordinates vehicle returns.
    /// </summary>
    /// <param name="repository">Vehicle persistence port.</param>
    /// <param name="customerRepository">Customer persistence port.</param>
    /// <param name="unitOfWork">Unit of work.</param>
    /// <param name="timeProvider">Current-time provider.</param>
    /// <param name="appLogger">Application logger.</param>
    /// <param name="outputPort">Vehicle return output port.</param>
    /// <param name="mapper">Application mapper.</param>
    internal sealed class ReturnVehicleUseCase(
        IVehicleRepository repository,
        ICustomerRepository customerRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider,
        IAppLogger<ReturnVehicleUseCase> appLogger,
        IReturnVehicleOutputPort outputPort,
        IMapper mapper) : IUseCase<ReturnVehicleInput>
    {
        /// <inheritdoc />
        public async Task Execute(ReturnVehicleInput input)
        {
            ArgumentNullException.ThrowIfNull(input);
            appLogger.LogDebug(
                "Returning vehicle. Vehicle: {VehicleId}, Customer: {CustomerId}",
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
                        "Vehicle return rejected because vehicle was not found. Vehicle: {VehicleId}",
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
                        "Vehicle return rejected because customer was not found. Customer: {CustomerId}",
                        input.CustomerId);
                    outputPort.StandardHandle(
                        UseCaseResults.Failure<VehicleOutput>(
                            VehicleUseCaseError.CustomerNotFound,
                            $"Customer '{input.CustomerId}' was not found."));
                    return;
                }

                vehicle.Return(customerId, timeProvider.GetUtcNow());
                var persistenceResult = await repository.TryReturn(vehicle, customerId).ConfigureAwait(false);
                if (persistenceResult == VehiclePersistenceResult.Success)
                {
                    await unitOfWork.Save().ConfigureAwait(false);
                    appLogger.LogInformation(
                        "Vehicle returned. Vehicle: {VehicleId}, Customer: {CustomerId}",
                        input.VehicleId,
                        input.CustomerId);
                    outputPort.StandardHandle(
                        UseCaseResults.Success(mapper.Map<VehicleOutput>(vehicle)));
                    return;
                }

                appLogger.LogWarning(
                    "Concurrent return rejected because rental state changed. Vehicle: {VehicleId}",
                    input.VehicleId);
                outputPort.StandardHandle(
                    UseCaseResults.Failure<VehicleOutput>(
                        VehicleUseCaseError.VehicleStateChanged,
                        "The active rental changed concurrently."));
            }
            catch (VehicleDomainException exception)
            {
                var error = VehicleUseCaseError.InvalidRequest;
                if (exception.Error == VehicleDomainError.VehicleNotRented)
                {
                    error = VehicleUseCaseError.VehicleNotRented;
                }
                else if (exception.Error == VehicleDomainError.VehicleRentedByAnotherCustomer)
                {
                    error = VehicleUseCaseError.VehicleRentedByAnotherCustomer;
                }

                appLogger.LogWarning(
                    "Vehicle return domain validation failed. Error: {DomainError}, Message: {Message}",
                    exception.Error,
                    exception.Message);
                outputPort.StandardHandle(
                    UseCaseResults.Failure<VehicleOutput>(error, exception.Message));
            }
            catch (CustomerDomainException exception)
            {
                appLogger.LogWarning(
                    "Vehicle return customer validation failed. Error: {DomainError}, Message: {Message}",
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
