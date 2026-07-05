using System;

namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>
    /// Uniquely identifies a rental.
    /// </summary>
    public sealed record RentalId
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RentalId"/> class.
        /// </summary>
        /// <param name="value">Identifier value.</param>
        public RentalId(Guid value)
        {
            if (value == Guid.Empty)
            {
                throw new VehicleDomainException(
                    VehicleDomainError.InvalidRentalId,
                    "Rental identifier cannot be empty.");
            }

            Value = value;
        }

        /// <summary>
        /// Gets the identifier value.
        /// </summary>
        public Guid Value { get; }

        /// <summary>
        /// Creates a new rental identifier.
        /// </summary>
        /// <returns>A new rental identifier.</returns>
        public static RentalId New() => new(Guid.NewGuid());

        /// <inheritdoc />
        public override string ToString() => Value.ToString();
    }
}
