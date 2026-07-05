using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle
{
    /// <summary>
    /// Vehicle data returned by application use cases.
    /// </summary>
    public sealed record VehicleOutput(
        Guid Id,
        string Vin,
        string LicensePlate,
        string Model,
        DateOnly ManufactureDate,
        bool Available);
}
