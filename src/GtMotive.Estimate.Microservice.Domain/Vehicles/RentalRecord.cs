using System;
using GtMotive.Estimate.Microservice.Domain.Customers;

namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>
    /// Represents a completed vehicle rental.
    /// </summary>
    public sealed class RentalRecord
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RentalRecord"/> class.
        /// </summary>
        /// <param name="id">Rental identifier.</param>
        /// <param name="customerId">Customer identifier.</param>
        /// <param name="rentedAtUtc">Rental start in UTC.</param>
        /// <param name="returnedAtUtc">Rental end in UTC.</param>
        public RentalRecord(
            RentalId id,
            CustomerId customerId,
            DateTimeOffset rentedAtUtc,
            DateTimeOffset returnedAtUtc)
        {
            ArgumentNullException.ThrowIfNull(id);
            ArgumentNullException.ThrowIfNull(customerId);
            ActiveRental.EnsureUtc(rentedAtUtc, nameof(rentedAtUtc));
            ActiveRental.EnsureUtc(returnedAtUtc, nameof(returnedAtUtc));

            if (returnedAtUtc < rentedAtUtc)
            {
                throw new VehicleDomainException(
                    VehicleDomainError.InvalidRentalDate,
                    "Return date cannot precede the rental date.");
            }

            Id = id;
            CustomerId = customerId;
            RentedAtUtc = rentedAtUtc;
            ReturnedAtUtc = returnedAtUtc;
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
        /// Gets the rental end in UTC.
        /// </summary>
        public DateTimeOffset ReturnedAtUtc { get; }
    }
}
