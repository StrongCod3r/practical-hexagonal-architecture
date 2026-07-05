using System;
using FluentAssertions;
using GtMotive.Estimate.Microservice.Domain.Customers;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.Domain.Vehicles
{
    /// <summary>
    /// Unit tests for vehicle business rules.
    /// </summary>
    public sealed class VehicleTests
    {
        /// <summary>
        /// Verifies that a vehicle exactly five years old can enter the fleet.
        /// </summary>
        [Fact]
        public void CreateAcceptsVehicleAtFiveYearBoundary()
        {
            var today = new DateOnly(2026, 7, 5);

            var vehicle = CreateVehicle(today.AddYears(-5), today);

            vehicle.IsAvailable.Should().BeTrue();
        }

        /// <summary>
        /// Verifies that a vehicle older than five years is rejected.
        /// </summary>
        [Fact]
        public void CreateRejectsVehicleOlderThanFiveYears()
        {
            var today = new DateOnly(2026, 7, 5);

            var action = () => CreateVehicle(today.AddYears(-5).AddDays(-1), today);

            action.Should()
                .Throw<VehicleDomainException>()
                .Which.Error.Should()
                .Be(VehicleDomainError.VehicleTooOld);
        }

        /// <summary>
        /// Verifies that a future manufacture date is rejected.
        /// </summary>
        [Fact]
        public void CreateRejectsFutureManufactureDate()
        {
            var today = new DateOnly(2026, 7, 5);

            var action = () => CreateVehicle(today.AddDays(1), today);

            action.Should()
                .Throw<VehicleDomainException>()
                .Which.Error.Should()
                .Be(VehicleDomainError.InvalidManufactureDate);
        }

        /// <summary>
        /// Verifies that an already rented vehicle cannot be rented again.
        /// </summary>
        [Fact]
        public void RentRejectsSecondActiveRental()
        {
            var today = new DateOnly(2026, 7, 5);
            var vehicle = CreateVehicle(today.AddYears(-1), today);
            vehicle.Rent(
                RentalId.New(),
                new CustomerId(Guid.NewGuid()),
                new DateTimeOffset(2026, 7, 5, 10, 0, 0, TimeSpan.Zero));

            var action = () => vehicle.Rent(
                RentalId.New(),
                new CustomerId(Guid.NewGuid()),
                new DateTimeOffset(2026, 7, 5, 11, 0, 0, TimeSpan.Zero));

            action.Should()
                .Throw<VehicleDomainException>()
                .Which.Error.Should()
                .Be(VehicleDomainError.VehicleAlreadyRented);
        }

        /// <summary>
        /// Verifies that returning a vehicle closes its active rental.
        /// </summary>
        [Fact]
        public void ReturnCompletesRentalAndMakesVehicleAvailable()
        {
            var today = new DateOnly(2026, 7, 5);
            var personId = new CustomerId(Guid.NewGuid());
            var rentedAt = new DateTimeOffset(
                2026,
                7,
                5,
                10,
                0,
                0,
                TimeSpan.Zero);
            var returnedAt = rentedAt.AddHours(2);
            var vehicle = CreateVehicle(today.AddYears(-1), today);
            var rental = vehicle.Rent(RentalId.New(), personId, rentedAt);

            var completedRental = vehicle.Return(personId, returnedAt);

            completedRental.Id.Should().Be(rental.Id);
            completedRental.CustomerId.Should().Be(personId);
            completedRental.RentedAtUtc.Should().Be(rentedAt);
            completedRental.ReturnedAtUtc.Should().Be(returnedAt);
            vehicle.IsAvailable.Should().BeTrue();
        }

        /// <summary>
        /// Verifies that only the active renter can return a vehicle.
        /// </summary>
        [Fact]
        public void ReturnRejectsDifferentPerson()
        {
            var today = new DateOnly(2026, 7, 5);
            var vehicle = CreateVehicle(today.AddYears(-1), today);
            vehicle.Rent(
                RentalId.New(),
                new CustomerId(Guid.NewGuid()),
                new DateTimeOffset(2026, 7, 5, 10, 0, 0, TimeSpan.Zero));

            var action = () => vehicle.Return(
                new CustomerId(Guid.NewGuid()),
                new DateTimeOffset(2026, 7, 5, 11, 0, 0, TimeSpan.Zero));

            action.Should()
                .Throw<VehicleDomainException>()
                .Which.Error.Should()
                .Be(VehicleDomainError.VehicleRentedByAnotherCustomer);
        }

        private static Vehicle CreateVehicle(DateOnly manufactureDate, DateOnly today)
        {
            return Vehicle.Create(
                VehicleId.New(),
                new Vin("WVWZZZ1JZXW000001"),
                new LicensePlate("1234ABC"),
                "Golf",
                new ManufactureDate(manufactureDate),
                today);
        }
    }
}
