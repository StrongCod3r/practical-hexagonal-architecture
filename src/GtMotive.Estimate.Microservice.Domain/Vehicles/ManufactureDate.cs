using System;
using System.Globalization;

namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>
    /// Vehicle manufacture date.
    /// </summary>
    public sealed record ManufactureDate
    {
        /// <summary>
        /// Maximum age accepted when a vehicle enters the fleet.
        /// </summary>
        public const int MaximumAgeInYears = 5;

        /// <summary>
        /// Initializes a new instance of the <see cref="ManufactureDate"/> class.
        /// </summary>
        /// <param name="value">Manufacture date.</param>
        public ManufactureDate(DateOnly value)
        {
            if (value == DateOnly.MinValue)
            {
                throw new VehicleDomainException(
                    VehicleDomainError.InvalidManufactureDate,
                    "Manufacture date is required.");
            }

            Value = value;
        }

        /// <summary>
        /// Gets the manufacture date.
        /// </summary>
        public DateOnly Value { get; }

        /// <summary>
        /// Ensures that a vehicle can enter the fleet on the supplied date.
        /// </summary>
        /// <param name="today">Current civil date.</param>
        public void EnsureEligibleOn(DateOnly today)
        {
            ArgumentOutOfRangeException.ThrowIfEqual(today, DateOnly.MinValue);

            if (Value > today)
            {
                throw new VehicleDomainException(
                    VehicleDomainError.InvalidManufactureDate,
                    "Manufacture date cannot be in the future.");
            }

            if (Value < today.AddYears(-MaximumAgeInYears))
            {
                throw new VehicleDomainException(
                    VehicleDomainError.VehicleTooOld,
                    $"A vehicle cannot be more than {MaximumAgeInYears} years old when it enters the fleet.");
            }
        }

        /// <inheritdoc />
        public override string ToString() => Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }
}
