using System;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Vehicles
{
    /// <summary>
    /// Converts vehicle application errors into HTTP problem details.
    /// </summary>
    internal static class VehicleProblemDetailsFactory
    {
        /// <summary>Creates a problem response for a failed vehicle use case.</summary>
        /// <typeparam name="T">Success payload type.</typeparam>
        /// <param name="result">Failed use-case result.</param>
        /// <param name="httpContext">Current HTTP context.</param>
        /// <returns>Problem action result.</returns>
        public static IActionResult Create<T>(
            UseCaseResult<T> result,
            HttpContext httpContext)
        {
            ArgumentNullException.ThrowIfNull(result);
            ArgumentNullException.ThrowIfNull(httpContext);

            var status = StatusCodes.Status409Conflict;
            if (result.Error == VehicleUseCaseError.InvalidRequest)
            {
                status = StatusCodes.Status400BadRequest;
            }
            else if (result.Error is VehicleUseCaseError.VehicleNotFound
                or VehicleUseCaseError.CustomerNotFound)
            {
                status = StatusCodes.Status404NotFound;
            }

            var title = status switch
            {
                StatusCodes.Status400BadRequest => "Invalid request",
                StatusCodes.Status404NotFound when
                    result.Error == VehicleUseCaseError.CustomerNotFound => "Customer not found",
                StatusCodes.Status404NotFound => "Vehicle not found",
                _ => "Business conflict",
            };
            var code = ToCode(result.Error);
            var problem = new ProblemDetails
            {
                Type = $"https://example.net/problems/{code.Replace('_', '-')}",
                Title = title,
                Status = status,
                Detail = result.Message,
                Instance = httpContext.Request.Path,
            };
            problem.Extensions["code"] = code;
            problem.Extensions["traceId"] = httpContext.TraceIdentifier;

            return new ObjectResult(problem) { StatusCode = status };
        }

        private static string ToCode(VehicleUseCaseError error)
        {
            return error switch
            {
                VehicleUseCaseError.None => "unknown_error",
                VehicleUseCaseError.InvalidRequest => "invalid_request",
                VehicleUseCaseError.VehicleNotFound => "vehicle_not_found",
                VehicleUseCaseError.CustomerNotFound => "customer_not_found",
                VehicleUseCaseError.VinAlreadyExists => "vin_already_exists",
                VehicleUseCaseError.LicensePlateAlreadyExists => "license_plate_already_exists",
                VehicleUseCaseError.VehicleAlreadyRented => "vehicle_already_rented",
                VehicleUseCaseError.CustomerAlreadyHasRental => "customer_already_has_rental",
                VehicleUseCaseError.VehicleNotRented => "vehicle_not_rented",
                VehicleUseCaseError.VehicleRentedByAnotherCustomer => "vehicle_rented_by_another_customer",
                VehicleUseCaseError.VehicleStateChanged => "vehicle_state_changed",
                _ => "unknown_error",
            };
        }
    }
}
