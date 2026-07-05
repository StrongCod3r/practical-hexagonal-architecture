using System;
using GtMotive.Estimate.Microservice.Domain.Customers;

namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>
    /// Represents an open vehicle rental.
    /// </summary>
    public sealed class ActiveRental
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ActiveRental"/> class.
        /// </summary>
        /// <param name="id">Rental identifier.</param>
        /// <param name="customerId">Customer identifier.</param>
        /// <param name="rentedAtUtc">Rental start in UTC.</param>
        public ActiveRental(RentalId id, CustomerId customerId, DateTimeOffset rentedAtUtc)
        {
            ArgumentNullException.ThrowIfNull(id);
            ArgumentNullException.ThrowIfNull(customerId);
            EnsureUtc(rentedAtUtc, nameof(rentedAtUtc));

            Id = id;
            CustomerId = customerId;
            RentedAtUtc = rentedAtUtc;
        }

        /// <summary>
        /// Gets the rental identifier.
        /// </summary>
        public RentalId Id { get; }

        /// <summary>
        /// Gets the customer identifier.
        /// </summary>
        public CustomerId CustomerId { get; }

        /// <summary>
        /// Gets the rental start in UTC.
        /// </summary>
        public DateTimeOffset RentedAtUtc { get; }

        /// <summary>
        /// Ensures that a timestamp is a valid UTC value.
        /// </summary>
        /// <param name="value">Timestamp to validate.</param>
        /// <param name="parameterName">Source parameter name.</param>
        internal static void EnsureUtc(DateTimeOffset value, string parameterName)
        {
            if (value == default || value.Offset != TimeSpan.Zero)
            {
                throw new VehicleDomainException(
                    VehicleDomainError.InvalidRentalDate,
                    $"{parameterName} must be a valid UTC timestamp.");
            }
        }
    }
}
