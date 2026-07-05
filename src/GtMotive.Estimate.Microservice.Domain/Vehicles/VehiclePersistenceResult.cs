namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>
    /// Describes persistence outcomes that require business-level handling.
    /// </summary>
    public enum VehiclePersistenceResult
    {
        /// <summary>The persistence operation succeeded.</summary>
        Success,

        /// <summary>The VIN already exists.</summary>
        VinAlreadyExists,

        /// <summary>The license plate already exists.</summary>
        LicensePlateAlreadyExists,

        /// <summary>The persisted vehicle changed concurrently.</summary>
        VehicleStateChanged,

        /// <summary>The customer already has an active rental.</summary>
        CustomerAlreadyHasRental,
    }
}
