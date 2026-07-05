using System;
using GtMotive.Estimate.Microservice.Domain.Customers;

namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>
    /// Vehicle seggregate.
    /// </summary>
    public sealed class Vehicle
    {
        /// <summary>
        /// Maximum supported model length.
        /// </summary>
        public const int MaxDescriptionLength = 100;

        private Vehicle(VehicleId id, Vin vin, LicensePlate plate, string model, ManufactureDate manufactureDate, ActiveRental currentRental)
        {
            ArgumentNullException.ThrowIfNull(id);
            ArgumentNullException.ThrowIfNull(vin);
            ArgumentNullException.ThrowIfNull(plate);
            ArgumentNullException.ThrowIfNull(model);
            ArgumentNullException.ThrowIfNull(manufactureDate);

            Id = id;
            Vin = vin;
            LincesePlate = plate;
            Model = NormalizeDescription(model, nameof(model), VehicleDomainError.InvalidModel);
            ManufactureDate = manufactureDate;
            CurrentRental = currentRental;
        }

        /// <summary>
        /// Gets the vehicle identifier.
        /// </summary>
        public VehicleId Id { get; }

        /// <summary>
        /// Gets the VIN.
        /// </summary>
        public Vin Vin { get; }

        /// <summary>
        /// Gets the license plate.
        /// </summary>
        public LicensePlate LincesePlate { get; }

        /// <summary>
        /// Gets the vehicle model.
        /// </summary>
        public string Model { get; }

        /// <summary>
        /// Gets the manufacture date.
        /// </summary>
        public ManufactureDate ManufactureDate { get; }

        /// <summary>
        /// Gets the active rental, if any.
        /// </summary>
        public ActiveRental CurrentRental { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the vehicle can be rented.
        /// </summary>
        public bool IsAvailable => CurrentRental is null;

        /// <summary>
        /// Creates a vehicle that is eligible to enter the fleet.
        /// </summary>
        /// <param name="id">Vehicle identifier.</param>
        /// <param name="vin">VIN.</param>
        /// <param name="plate">License plate.</param>
        /// <param name="model">Vehicle model.</param>
        /// <param name="manufactureDate">Manufacture date.</param>
        /// <param name="today">Current date.</param>
        /// <returns>A new available vehicle.</returns>
        public static Vehicle Create(
            VehicleId id,
            Vin vin,
            LicensePlate plate,
            string model,
            ManufactureDate manufactureDate,
            DateOnly today)
        {
            ArgumentNullException.ThrowIfNull(manufactureDate);
            manufactureDate.EnsureEligibleOn(today);

            return new Vehicle(
                id,
                vin,
                plate,
                model,
                manufactureDate,
                null);
        }

        /// <summary>
        /// Rehydrates a vehicle persisted by an infrastructure adapter.
        /// </summary>
        /// <param name="id">Vehicle identifier.</param>
        /// <param name="vin">VIN.</param>
        /// <param name="plate">License plate.</param>
        /// <param name="model">Vehicle model.</param>
        /// <param name="manufactureDate">Manufacture date.</param>
        /// <param name="currentRental">Active rental, if any.</param>
        /// <returns>The rehydrated vehicle.</returns>
        public static Vehicle Rehydrate(
            VehicleId id,
            Vin vin,
            LicensePlate plate,
            string model,
            ManufactureDate manufactureDate,
            ActiveRental currentRental)
        {
            return new Vehicle(id, vin, plate, model, manufactureDate, currentRental);
        }

        /// <summary>
        /// Starts a rental.
        /// </summary>
        /// <param name="rentalId">Rental identifier.</param>
        /// <param name="customerId">Customer renting the vehicle.</param>
        /// <param name="rentedAtUtc">Rental start in UTC.</param>
        /// <returns>The active rental.</returns>
        public ActiveRental Rent(RentalId rentalId, CustomerId customerId, DateTimeOffset rentedAtUtc)
        {
            if (!IsAvailable)
            {
                throw new VehicleDomainException(
                    VehicleDomainError.VehicleAlreadyRented,
                    $"Vehicle '{Id}' is already rented.");
            }

            CurrentRental = new ActiveRental(rentalId, customerId, rentedAtUtc);
            return CurrentRental;
        }

        /// <summary>
        /// Completes the active rental.
        /// </summary>
        /// <param name="customerId">Customer returning the vehicle.</param>
        /// <param name="returnedAtUtc">Return date in UTC.</param>
        /// <returns>The completed rental record.</returns>
        public RentalRecord Return(CustomerId customerId, DateTimeOffset returnedAtUtc)
        {
            ArgumentNullException.ThrowIfNull(customerId);

            if (CurrentRental is null)
            {
                throw new VehicleDomainException(
                    VehicleDomainError.VehicleNotRented,
                    $"Vehicle '{Id}' is not rented.");
            }

            if (CurrentRental.CustomerId != customerId)
            {
                throw new VehicleDomainException(
                    VehicleDomainError.VehicleRentedByAnotherCustomer,
                    $"Vehicle '{Id}' is rented by another customer.");
            }

            var completedRental = new RentalRecord(
                CurrentRental.Id,
                CurrentRental.CustomerId,
                CurrentRental.RentedAtUtc,
                returnedAtUtc);

            CurrentRental = null;

            return completedRental;
        }

        private static string NormalizeDescription(
           string value,
           string fieldName,
           VehicleDomainError error)
        {
            var normalizedValue = value?.Trim();

            return string.IsNullOrWhiteSpace(normalizedValue)
                || normalizedValue.Length > MaxDescriptionLength
                ? throw new VehicleDomainException(
                    error,
                    $"{fieldName} must contain between 1 and {MaxDescriptionLength} characters.")
                : normalizedValue;
        }
    }
}
