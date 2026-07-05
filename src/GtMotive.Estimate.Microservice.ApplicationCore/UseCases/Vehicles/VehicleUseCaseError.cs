namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle
{
    /// <summary>
    /// Expected errors produced by vehicle use cases.
    /// </summary>
    public enum VehicleUseCaseError
    {
        /// <summary>No error.</summary>
        None,

        /// <summary>The request violates a validation rule.</summary>
        InvalidRequest,

        /// <summary>The vehicle does not exist.</summary>
        VehicleNotFound,

        /// <summary>The customer does not exist.</summary>
        CustomerNotFound,

        /// <summary>The VIN is already registered.</summary>
        VinAlreadyExists,

        /// <summary>The license plate is already registered.</summary>
        LicensePlateAlreadyExists,

        /// <summary>The vehicle is already rented.</summary>
        VehicleAlreadyRented,

        /// <summary>The customer already has an active rental.</summary>
        CustomerAlreadyHasRental,

        /// <summary>The vehicle is not currently rented.</summary>
        VehicleNotRented,

        /// <summary>The vehicle is rented by another customer.</summary>
        VehicleRentedByAnotherCustomer,

        /// <summary>The vehicle changed concurrently.</summary>
        VehicleStateChanged,
    }
}
