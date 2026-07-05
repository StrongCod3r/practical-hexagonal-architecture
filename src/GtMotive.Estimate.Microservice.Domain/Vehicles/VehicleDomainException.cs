using System;

namespace GtMotive.Estimate.Microservice.Domain.Vehicles
{
    /// <summary>
    /// Represents a vehicle domain rule violation.
    /// </summary>
    public sealed class VehicleDomainException : DomainException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="VehicleDomainException"/> class.
        /// </summary>
        public VehicleDomainException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VehicleDomainException"/> class.
        /// </summary>
        /// <param name="message">Error description.</param>
        public VehicleDomainException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VehicleDomainException"/> class.
        /// </summary>
        /// <param name="message">Error description.</param>
        /// <param name="innerException">Exception that caused this error.</param>
        public VehicleDomainException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VehicleDomainException"/> class.
        /// </summary>
        /// <param name="error">Domain error.</param>
        /// <param name="message">Error description.</param>
        public VehicleDomainException(VehicleDomainError error, string message)
            : base(message)
        {
            Error = error;
        }

        /// <summary>
        /// Gets the domain error.
        /// </summary>
        public VehicleDomainError Error { get; }
    }
}
