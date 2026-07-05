using System.Collections.Generic;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Customers;
using GtMotive.Estimate.Microservice.Domain.Vehicles;

namespace GtMotive.Estimate.Microservice.Domain.Interfaces
{
    /// <summary>
    /// Vehicle repository.
    /// </summary>
    public interface IVehicleRepository
    {
        /// <summary>Adds a vehicle.</summary>
        /// <param name="vehicle">Vehicle aggregate.</param>
        /// <returns>Persistence result.</returns>
        Task<VehiclePersistenceResult> Add(Vehicle vehicle);

        /// <summary>Gets a vehicle by identifier.</summary>
        /// <param name="vehicleId">Vehicle identifier.</param>
        /// <returns>The vehicle, or <see langword="null"/> when it does not exist.</returns>
        Task<Vehicle> GetById(VehicleId vehicleId);

        /// <summary>Lists available vehicles.</summary>
        /// <returns>Available vehicles.</returns>
        Task<IReadOnlyCollection<Vehicle>> ListAvailable();

        /// <summary>Checks whether a customer has an active rental.</summary>
        /// <param name="customerId">Customer identifier.</param>
        /// <returns><see langword="true"/> when an active rental exists.</returns>
        Task<bool> HasActiveRental(CustomerId customerId);

        /// <summary>Persists a newly-created active rental atomically.</summary>
        /// <param name="vehicle">Mutated vehicle aggregate.</param>
        /// <returns>Persistence result.</returns>
        Task<VehiclePersistenceResult> TryRent(Vehicle vehicle);

        /// <summary>Persists a vehicle return atomically.</summary>
        /// <param name="vehicle">Mutated vehicle aggregate.</param>
        /// <param name="customerId">Customer that owned the active rental.</param>
        /// <returns>Persistence result.</returns>
        Task<VehiclePersistenceResult> TryReturn(Vehicle vehicle, CustomerId customerId);
    }
}
