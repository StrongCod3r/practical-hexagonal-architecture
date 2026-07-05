using System;
using System.Threading.Tasks;
using FluentAssertions;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.RentVehicle;
using GtMotive.Estimate.Microservice.Domain.Customers;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.ApplicationCore.Vehicles
{
    /// <summary>
    /// Unit tests for the rent-vehicle use case.
    /// </summary>
    public sealed class RentVehicleUseCaseTests
    {
        private static readonly DateTimeOffset UtcNow =
            new(2026, 7, 5, 10, 0, 0, TimeSpan.Zero);

        /// <summary>
        /// Verifies that an available vehicle can be rented and committed.
        /// </summary>
        /// <returns>Task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteRentsAvailableVehicle()
        {
            var vehicle = CreateVehicle();
            var customerId = Guid.NewGuid();
            var repository = new Mock<IVehicleRepository>();
            var customerRepository = new Mock<ICustomerRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            var outputPort = new Mock<IRentVehicleOutputPort>();
            UseCaseResult<VehicleOutput> result = null;
            repository
                .Setup(instance => instance.GetById(vehicle.Id))
                .ReturnsAsync(vehicle);
            repository
                .Setup(instance => instance.HasActiveRental(new CustomerId(customerId)))
                .ReturnsAsync(false);
            customerRepository
                .Setup(instance => instance.ExistsAsync(new CustomerId(customerId)))
                .ReturnsAsync(true);
            repository
                .Setup(instance => instance.TryRent(vehicle))
                .ReturnsAsync(VehiclePersistenceResult.Success);
            unitOfWork.Setup(instance => instance.Save()).ReturnsAsync(1);
            outputPort
                .Setup(instance => instance.StandardHandle(
                    It.IsAny<UseCaseResult<VehicleOutput>>()))
                .Callback<UseCaseResult<VehicleOutput>>(value => result = value);
            var services = VehicleUseCaseTestServices.Create(
                repository.Object,
                unitOfWork.Object,
                UtcNow,
                customerRepository.Object);
            services.AddSingleton(outputPort.Object);
            await using var provider = services.BuildServiceProvider();
            var useCase = provider.GetRequiredService<IUseCase<RentVehicleInput>>();

            await useCase.Execute(new RentVehicleInput(vehicle.Id.Value, customerId));

            result.IsSuccess.Should().BeTrue();
            result.Value.Available.Should().BeFalse();
            vehicle.CurrentRental.CustomerId.Value.Should().Be(customerId);
            unitOfWork.Verify(instance => instance.Save(), Times.Once);
        }

        /// <summary>
        /// Verifies that a person with an active rental cannot rent another vehicle.
        /// </summary>
        /// <returns>Task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteRejectsPersonWithActiveRental()
        {
            var vehicle = CreateVehicle();
            var customerId = Guid.NewGuid();
            var repository = new Mock<IVehicleRepository>();
            var customerRepository = new Mock<ICustomerRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            var outputPort = new Mock<IRentVehicleOutputPort>();
            UseCaseResult<VehicleOutput> result = null;
            repository
                .Setup(instance => instance.GetById(vehicle.Id))
                .ReturnsAsync(vehicle);
            repository
                .Setup(instance => instance.HasActiveRental(new CustomerId(customerId)))
                .ReturnsAsync(true);
            customerRepository
                .Setup(instance => instance.ExistsAsync(new CustomerId(customerId)))
                .ReturnsAsync(true);
            outputPort
                .Setup(instance => instance.StandardHandle(
                    It.IsAny<UseCaseResult<VehicleOutput>>()))
                .Callback<UseCaseResult<VehicleOutput>>(value => result = value);
            var services = VehicleUseCaseTestServices.Create(
                repository.Object,
                unitOfWork.Object,
                UtcNow,
                customerRepository.Object);
            services.AddSingleton(outputPort.Object);
            await using var provider = services.BuildServiceProvider();
            var useCase = provider.GetRequiredService<IUseCase<RentVehicleInput>>();

            await useCase.Execute(new RentVehicleInput(vehicle.Id.Value, customerId));

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Be(VehicleUseCaseError.CustomerAlreadyHasRental);
            repository.Verify(
                instance => instance.TryRent(It.IsAny<Vehicle>()),
                Times.Never);
            unitOfWork.Verify(instance => instance.Save(), Times.Never);
        }

        /// <summary>
        /// Verifies that renting a missing vehicle returns the expected error.
        /// </summary>
        /// <returns>Task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteReportsMissingVehicle()
        {
            var repository = new Mock<IVehicleRepository>();
            var customerRepository = new Mock<ICustomerRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            var outputPort = new Mock<IRentVehicleOutputPort>();
            UseCaseResult<VehicleOutput> result = null;
            repository
                .Setup(instance => instance.GetById(It.IsAny<VehicleId>()))
                .ReturnsAsync((Vehicle)null);
            outputPort
                .Setup(instance => instance.StandardHandle(
                    It.IsAny<UseCaseResult<VehicleOutput>>()))
                .Callback<UseCaseResult<VehicleOutput>>(value => result = value);
            var services = VehicleUseCaseTestServices.Create(
                repository.Object,
                unitOfWork.Object,
                UtcNow,
                customerRepository.Object);
            services.AddSingleton(outputPort.Object);
            await using var provider = services.BuildServiceProvider();
            var useCase = provider.GetRequiredService<IUseCase<RentVehicleInput>>();

            await useCase.Execute(
                new RentVehicleInput(Guid.NewGuid(), Guid.NewGuid()));

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Be(VehicleUseCaseError.VehicleNotFound);
            unitOfWork.Verify(instance => instance.Save(), Times.Never);
        }

        /// <summary>
        /// Verifies that a rental requires an existing customer.
        /// </summary>
        /// <returns>Task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteReportsMissingCustomer()
        {
            var vehicle = CreateVehicle();
            var customerId = Guid.NewGuid();
            var repository = new Mock<IVehicleRepository>();
            var customerRepository = new Mock<ICustomerRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            var outputPort = new Mock<IRentVehicleOutputPort>();
            UseCaseResult<VehicleOutput> result = null;
            repository
                .Setup(instance => instance.GetById(vehicle.Id))
                .ReturnsAsync(vehicle);
            customerRepository
                .Setup(instance => instance.ExistsAsync(new CustomerId(customerId)))
                .ReturnsAsync(false);
            outputPort
                .Setup(instance => instance.StandardHandle(
                    It.IsAny<UseCaseResult<VehicleOutput>>()))
                .Callback<UseCaseResult<VehicleOutput>>(value => result = value);
            var services = VehicleUseCaseTestServices.Create(
                repository.Object,
                unitOfWork.Object,
                UtcNow,
                customerRepository.Object);
            services.AddSingleton(outputPort.Object);
            await using var provider = services.BuildServiceProvider();
            var useCase = provider.GetRequiredService<IUseCase<RentVehicleInput>>();

            await useCase.Execute(new RentVehicleInput(vehicle.Id.Value, customerId));

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Be(VehicleUseCaseError.CustomerNotFound);
            repository.Verify(
                instance => instance.TryRent(It.IsAny<Vehicle>()),
                Times.Never);
            unitOfWork.Verify(instance => instance.Save(), Times.Never);
        }

        private static Vehicle CreateVehicle()
        {
            return Vehicle.Create(
                VehicleId.New(),
                new Vin("WVWZZZ1JZXW000001"),
                new LicensePlate("1234ABC"),
                "Golf",
                new ManufactureDate(new DateOnly(2025, 1, 1)),
                new DateOnly(2026, 7, 5));
        }
    }
}
