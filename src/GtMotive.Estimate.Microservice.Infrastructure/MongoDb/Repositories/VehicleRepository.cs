using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Customers;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Documents;
using MongoDB.Driver;
using VehicleAggregate = GtMotive.Estimate.Microservice.Domain.Vehicles.Vehicle;

namespace GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Repositories
{
    /// <summary>
    /// MongoDB adapter for vehicle persistence.
    /// </summary>
    public sealed class VehicleRepository : IVehicleRepository
    {
        private readonly IMongoCollection<VehicleDocument> _vehicles;

        /// <summary>
        /// Initializes a new instance of the <see cref="VehicleRepository"/> class.
        /// </summary>
        /// <param name="mongoService">MongoDB service.</param>
        public VehicleRepository(MongoService mongoService)
        {
            ArgumentNullException.ThrowIfNull(mongoService);
            _vehicles = mongoService.Database.GetCollection<VehicleDocument>("vehicles");
        }

        /// <inheritdoc />
        public async Task<VehiclePersistenceResult> Add(VehicleAggregate vehicle)
        {
            ArgumentNullException.ThrowIfNull(vehicle);

            try
            {
                await _vehicles.InsertOneAsync(ToDocument(vehicle)).ConfigureAwait(false);
                return VehiclePersistenceResult.Success;
            }
            catch (MongoWriteException exception)
                when (exception.WriteError?.Category == ServerErrorCategory.DuplicateKey)
            {
                return exception.Message.Contains(
                    MongoIndexInitializer.VinIndexName,
                    StringComparison.Ordinal)
                    ? VehiclePersistenceResult.VinAlreadyExists
                    : VehiclePersistenceResult.LicensePlateAlreadyExists;
            }
        }

        /// <inheritdoc />
        public async Task<VehicleAggregate> GetById(VehicleId vehicleId)
        {
            ArgumentNullException.ThrowIfNull(vehicleId);

            var document = await _vehicles
                .Find(item => item.Id == vehicleId.Value.ToString())
                .FirstOrDefaultAsync()
                .ConfigureAwait(false);
            return document is null ? null : ToDomain(document);
        }

        /// <inheritdoc />
        public async Task<bool> HasActiveRental(CustomerId customerId)
        {
            ArgumentNullException.ThrowIfNull(customerId);

            return await _vehicles
                .Find(item =>
                    item.CurrentRental != null
                    && item.CurrentRental.PersonId == customerId.Value.ToString())
                .AnyAsync()
                .ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<IReadOnlyCollection<VehicleAggregate>> ListAvailable()
        {
            var documents = await _vehicles
                .Find(item => item.CurrentRental == null)
                .SortBy(item => item.LicensePlate)
                .ThenBy(item => item.Id)
                .ToListAsync()
                .ConfigureAwait(false);
            return documents.ConvertAll(ToDomain);
        }

        /// <inheritdoc />
        public async Task<VehiclePersistenceResult> TryRent(VehicleAggregate vehicle)
        {
            ArgumentNullException.ThrowIfNull(vehicle);

            try
            {
                var result = await _vehicles.ReplaceOneAsync(
                    item => item.Id == vehicle.Id.Value.ToString() && item.CurrentRental == null,
                    ToDocument(vehicle)).ConfigureAwait(false);
                return result.ModifiedCount == 1
                    ? VehiclePersistenceResult.Success
                    : VehiclePersistenceResult.VehicleStateChanged;
            }
            catch (MongoWriteException exception)
                when (exception.WriteError?.Category == ServerErrorCategory.DuplicateKey)
            {
                return VehiclePersistenceResult.CustomerAlreadyHasRental;
            }
        }

        /// <inheritdoc />
        public async Task<VehiclePersistenceResult> TryReturn(
            VehicleAggregate vehicle,
            CustomerId customerId)
        {
            ArgumentNullException.ThrowIfNull(vehicle);
            ArgumentNullException.ThrowIfNull(customerId);

            var result = await _vehicles.ReplaceOneAsync(
                item =>
                    item.Id == vehicle.Id.Value.ToString()
                    && item.CurrentRental != null
                    && item.CurrentRental.PersonId == customerId.Value.ToString(),
                ToDocument(vehicle)).ConfigureAwait(false);
            return result.ModifiedCount == 1
                ? VehiclePersistenceResult.Success
                : VehiclePersistenceResult.VehicleStateChanged;
        }

        private static VehicleAggregate ToDomain(VehicleDocument document)
        {
            var rental = document.CurrentRental is null
                ? null
                : new ActiveRental(
                    new RentalId(Guid.Parse(document.CurrentRental.Id)),
                    new CustomerId(Guid.Parse(document.CurrentRental.PersonId)),
                    new DateTimeOffset(
                        DateTime.SpecifyKind(document.CurrentRental.RentedAtUtc, DateTimeKind.Utc)));

            return VehicleAggregate.Rehydrate(
                new VehicleId(Guid.Parse(document.Id)),
                new Vin(document.Vin),
                new LicensePlate(document.LicensePlate),
                document.Model,
                new ManufactureDate(DateOnly.FromDateTime(document.ManufactureDate)),
                rental);
        }

        private static VehicleDocument ToDocument(VehicleAggregate vehicle)
        {
            return new VehicleDocument
            {
                Id = vehicle.Id.Value.ToString(),
                Vin = vehicle.Vin.Value,
                LicensePlate = vehicle.LincesePlate.Value,
                Model = vehicle.Model,
                ManufactureDate = vehicle.ManufactureDate.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
                CurrentRental = vehicle.CurrentRental is null
                    ? null
                    : new ActiveRentalDocument
                    {
                        Id = vehicle.CurrentRental.Id.Value.ToString(),
                        PersonId = vehicle.CurrentRental.CustomerId.Value.ToString(),
                        RentedAtUtc = vehicle.CurrentRental.RentedAtUtc.UtcDateTime,
                    },
            };
        }
    }
}
