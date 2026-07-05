using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.RentVehicle
{
    /// <summary>
    /// Input for renting a vehicle.
    /// </summary>
    public sealed record RentVehicleInput(Guid VehicleId, Guid CustomerId) : IUseCaseInput;
}
