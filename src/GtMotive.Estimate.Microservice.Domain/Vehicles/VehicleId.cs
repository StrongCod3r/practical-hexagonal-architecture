using System;

namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>
    /// Identify a vehicle.
    /// </summary>
    public sealed record class VehicleId
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="VehicleId"/> class.
        /// </summary>
        /// <param name="value">Identifier value.</param>
        public VehicleId(Guid value)
        {
            if (value == Guid.Empty)
            {
                throw new VehicleDomainException(
                    VehicleDomainError.InvalidVehicleId,
                    "Vehicle identifier cannot be empty.");
            }

            Value = value;
        }

        /// <summary>
        /// Gets the identifier value.
        /// </summary>
        public Guid Value { get; }

        /// <summary>
        /// Creates a new vehicle identifier.
        /// </summary>
        /// <returns>A new vehicle identifier.</returns>
        public static VehicleId New() => new(Guid.NewGuid());

        /// <inheritdoc />
        public override string ToString() => Value.ToString();
    }
}
