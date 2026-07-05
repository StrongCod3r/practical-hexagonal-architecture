using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle
{
    /// <summary>
    /// Represents the typed outcome of a vehicle use case.
    /// </summary>
    /// <typeparam name="T">Success payload type.</typeparam>
    public sealed class UseCaseResult<T> : IUseCaseOutput
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UseCaseResult{T}"/> class.
        /// </summary>
        /// <param name="value">Success payload.</param>
        internal UseCaseResult(T value)
        {
            IsSuccess = true;
            Value = value;
            Error = VehicleUseCaseError.None;
            Message = string.Empty;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UseCaseResult{T}"/> class.
        /// </summary>
        /// <param name="error">Failure code.</param>
        /// <param name="message">Failure description.</param>
        internal UseCaseResult(VehicleUseCaseError error, string message)
        {
            if (error == VehicleUseCaseError.None)
            {
                throw new ArgumentOutOfRangeException(nameof(error));
            }

            IsSuccess = false;
            Error = error;
            Message = message;
            Value = default;
        }

        /// <summary>Gets a value indicating whether the operation succeeded.</summary>
        public bool IsSuccess { get; }

        /// <summary>Gets the success payload.</summary>
        public T Value { get; }

        /// <summary>Gets the expected failure code.</summary>
        public VehicleUseCaseError Error { get; }

        /// <summary>Gets the expected failure description.</summary>
        public string Message { get; }
    }
}
