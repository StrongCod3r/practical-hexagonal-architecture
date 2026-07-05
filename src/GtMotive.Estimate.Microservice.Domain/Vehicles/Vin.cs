using System.Linq;

namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>
    /// Vehicle identification number.
    /// </summary>
    public sealed record Vin
    {
        /// <summary>
        /// Standard VIN length.
        /// </summary>
        public const int Length = 17;

        /// <summary>
        /// Initializes a new instance of the <see cref="Vin"/> class.
        /// </summary>
        /// <param name="value">VIN value.</param>
        public Vin(string value)
        {
            var normalizedValue = value?.Trim().ToUpperInvariant();

            if (normalizedValue is null
                || normalizedValue.Length != Length
                || normalizedValue.Any(character => !IsAllowedCharacter(character)))
            {
                throw new VehicleDomainException(
                    VehicleDomainError.InvalidVin,
                    "VIN must contain exactly 17 uppercase letters or digits and cannot contain I, O or Q.");
            }

            Value = normalizedValue;
        }

        /// <summary>
        /// Gets the normalized VIN.
        /// </summary>
        public string Value { get; }

        /// <inheritdoc />
        public override string ToString() => Value;

        private static bool IsAllowedCharacter(char character)
        {
            return character is (>= '0' and <= '9')
                or (>= 'A' and <= 'Z' and not ('I' or 'O' or 'Q'));
        }
    }
}
