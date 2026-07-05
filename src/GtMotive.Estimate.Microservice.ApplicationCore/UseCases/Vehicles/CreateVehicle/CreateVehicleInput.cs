using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.CreateVehicle
{
    /// <summary>
    /// Input for creating a fleet vehicle.
    /// </summary>
    public sealed record CreateVehicleInput(
        string Vin,
        string LicensePlate,
        string Model,
        DateOnly ManufactureDate) : IUseCaseInput
    {
    }
}
