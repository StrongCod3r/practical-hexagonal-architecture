namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>
    /// Identifies vehicle domain rule violations.
    /// </summary>
    public enum VehicleDomainError
    {
        /// <summary>No specific error was supplied.</summary>
        Unknown,

        /// <summary>The vehicle identifier is invalid.</summary>
        InvalidVehicleId,

        /// <summary>The rental identifier is invalid.</summary>
        InvalidRentalId,

        /// <summary>The customer identifier is invalid.</summary>
        InvalidCustomerId,

        /// <summary>The VIN is invalid.</summary>
        InvalidVin,

        /// <summary>The license plate is invalid.</summary>
        InvalidLicensePlate,

        /// <summary>The vehicle make is invalid.</summary>
        InvalidMake,

        /// <summary>The vehicle model is invalid.</summary>
        InvalidModel,

        /// <summary>The manufacture date is invalid.</summary>
        InvalidManufactureDate,

        /// <summary>The vehicle exceeds the fleet entry age.</summary>
        VehicleTooOld,

        /// <summary>The vehicle already has an active rental.</summary>
        VehicleAlreadyRented,

        /// <summary>The vehicle has no active rental.</summary>
        VehicleNotRented,

        /// <summary>The vehicle is rented by a different customer.</summary>
        VehicleRentedByAnotherCustomer,

        /// <summary>A rental timestamp or period is invalid.</summary>
        InvalidRentalDate,

        /// <summary>A rental identifier is duplicated in the history.</summary>
        DuplicateRental,
    }
}
