namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>
    /// Vehicle license plate.
    /// </summary>
    public sealed record LicensePlate
    {
        /// <summary>
        /// Maximum supported license plate length.
        /// </summary>
        public const int MaxLength = 15;

        /// <summary>
        /// Initializes a new instance of the <see cref="LicensePlate"/> class.
        /// </summary>
        /// <param name="value">License plate value.</param>
        public LicensePlate(string value)
        {
            var normalizedValue = value?.Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(normalizedValue) || normalizedValue.Length > MaxLength)
            {
                throw new VehicleDomainException(
                    VehicleDomainError.InvalidLicensePlate,
                    $"License plate must contain between 1 and {MaxLength} characters.");
            }

            Value = normalizedValue;
        }

        /// <summary>
        /// Gets the normalized license plate.
        /// </summary>
        public string Value { get; }

        /// <inheritdoc />
        public override string ToString() => Value;
    }
}
