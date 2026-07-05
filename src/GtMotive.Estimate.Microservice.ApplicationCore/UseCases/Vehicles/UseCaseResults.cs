namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle
{
    /// <summary>
    /// Creates typed use-case results without exposing constructors publicly.
    /// </summary>
    public static class UseCaseResults
    {
        /// <summary>Creates a successful result.</summary>
        /// <typeparam name="T">Success payload type.</typeparam>
        /// <param name="value">Success payload.</param>
        /// <returns>Successful result.</returns>
        public static UseCaseResult<T> Success<T>(T value)
        {
            return new UseCaseResult<T>(value);
        }

        /// <summary>Creates a failed result.</summary>
        /// <typeparam name="T">Success payload type.</typeparam>
        /// <param name="error">Failure code.</param>
        /// <param name="message">Failure description.</param>
        /// <returns>Failed result.</returns>
        public static UseCaseResult<T> Failure<T>(
            VehicleUseCaseError error,
            string message)
        {
            return new UseCaseResult<T>(error, message);
        }
    }
}
