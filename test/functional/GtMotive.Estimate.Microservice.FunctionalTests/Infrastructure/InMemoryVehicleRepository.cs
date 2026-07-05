using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Customers;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using VehicleAggregate = GtMotive.Estimate.Microservice.Domain.Vehicles.Vehicle;

namespace GtMotive.Estimate.Microservice.FunctionalTests.Infrastructure
{
    internal sealed class InMemoryVehicleRepository : IVehicleRepository
    {
#pragma warning disable IDE0028 // Collection expressions conflict with the configured StyleCop version.
        private readonly List<VehicleAggregate> _vehicles = new();
#pragma warning restore IDE0028

        public Task<VehiclePersistenceResult> Add(VehicleAggregate vehicle)
        {
            ArgumentNullException.ThrowIfNull(vehicle);

            if (_vehicles.Exists(item => item.Vin == vehicle.Vin))
            {
                return Task.FromResult(VehiclePersistenceResult.VinAlreadyExists);
            }

            if (_vehicles.Exists(item => item.LincesePlate == vehicle.LincesePlate))
            {
                return Task.FromResult(VehiclePersistenceResult.LicensePlateAlreadyExists);
            }

            _vehicles.Add(vehicle);
            return Task.FromResult(VehiclePersistenceResult.Success);
        }

        public Task<VehicleAggregate> GetById(VehicleId vehicleId)
        {
            ArgumentNullException.ThrowIfNull(vehicleId);
            return Task.FromResult(_vehicles.Find(item => item.Id == vehicleId));
        }

        public Task<IReadOnlyCollection<VehicleAggregate>> ListAvailable()
        {
            IReadOnlyCollection<VehicleAggregate> vehicles =
                _vehicles.FindAll(item => item.IsAvailable);
            return Task.FromResult(vehicles);
        }

        public Task<bool> HasActiveRental(CustomerId customerId)
        {
            ArgumentNullException.ThrowIfNull(customerId);
            return Task.FromResult(
                _vehicles.Exists(item => item.CurrentRental?.CustomerId == customerId));
        }

        public Task<VehiclePersistenceResult> TryRent(VehicleAggregate vehicle)
        {
            ArgumentNullException.ThrowIfNull(vehicle);
            return Task.FromResult(VehiclePersistenceResult.Success);
        }

        public Task<VehiclePersistenceResult> TryReturn(
            VehicleAggregate vehicle,
            CustomerId customerId)
        {
            ArgumentNullException.ThrowIfNull(vehicle);
            ArgumentNullException.ThrowIfNull(customerId);
            return Task.FromResult(VehiclePersistenceResult.Success);
        }
    }
}
