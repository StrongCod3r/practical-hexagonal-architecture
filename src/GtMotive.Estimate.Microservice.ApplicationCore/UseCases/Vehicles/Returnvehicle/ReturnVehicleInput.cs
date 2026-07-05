using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.ReturnVehicle
{
    /// <summary>
    /// Input for returning a rented vehicle.
    /// </summary>
    public sealed record ReturnVehicleInput(Guid VehicleId, Guid CustomerId) : IUseCaseInput;
}
