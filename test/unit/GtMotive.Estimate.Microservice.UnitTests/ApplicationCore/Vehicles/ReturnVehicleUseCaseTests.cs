using System;
using System.Threading.Tasks;
using FluentAssertions;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.ReturnVehicle;
using GtMotive.Estimate.Microservice.Domain.Customers;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.ApplicationCore.Vehicles
{
    /// <summary>
    /// Unit tests for the return-vehicle use case.
    /// </summary>
    public sealed class ReturnVehicleUseCaseTests
    {
        private static readonly DateTimeOffset UtcNow =
            new(2026, 7, 5, 12, 0, 0, TimeSpan.Zero);

        /// <summary>
        /// Verifies that the active renter can return and commit a vehicle.
        /// </summary>
        /// <returns>Task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteReturnsVehicleForActiveRenter()
        {
            var customerId = new CustomerId(Guid.NewGuid());
            var vehicle = CreateRentedVehicle(customerId);
            var repository = new Mock<IVehicleRepository>();
            var customerRepository = new Mock<ICustomerRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            var outputPort = new Mock<IReturnVehicleOutputPort>();
            UseCaseResult<VehicleOutput> result = null;
            repository
                .Setup(instance => instance.GetById(vehicle.Id))
                .ReturnsAsync(vehicle);
            repository
                .Setup(instance => instance.TryReturn(vehicle, customerId))
                .ReturnsAsync(VehiclePersistenceResult.Success);
            customerRepository
                .Setup(instance => instance.ExistsAsync(customerId))
                .ReturnsAsync(true);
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
            var useCase =
                provider.GetRequiredService<IUseCase<ReturnVehicleInput>>();

            await useCase.Execute(
                new ReturnVehicleInput(vehicle.Id.Value, customerId.Value));

            result.IsSuccess.Should().BeTrue();
            result.Value.Available.Should().BeTrue();
            vehicle.CurrentRental.Should().BeNull();
            unitOfWork.Verify(instance => instance.Save(), Times.Once);
        }

        /// <summary>
        /// Verifies that a different person cannot return the vehicle.
        /// </summary>
        /// <returns>Task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteRejectsDifferentPerson()
        {
            var renterId = new CustomerId(Guid.NewGuid());
            var otherPersonId = Guid.NewGuid();
            var vehicle = CreateRentedVehicle(renterId);
            var repository = new Mock<IVehicleRepository>();
            var customerRepository = new Mock<ICustomerRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            var outputPort = new Mock<IReturnVehicleOutputPort>();
            UseCaseResult<VehicleOutput> result = null;
            repository
                .Setup(instance => instance.GetById(vehicle.Id))
                .ReturnsAsync(vehicle);
            customerRepository
                .Setup(instance => instance.ExistsAsync(new CustomerId(otherPersonId)))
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
            var useCase =
                provider.GetRequiredService<IUseCase<ReturnVehicleInput>>();

            await useCase.Execute(
                new ReturnVehicleInput(vehicle.Id.Value, otherPersonId));

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Be(
                VehicleUseCaseError.VehicleRentedByAnotherCustomer);
            repository.Verify(
                instance => instance.TryReturn(
                    It.IsAny<Vehicle>(),
                    It.IsAny<CustomerId>()),
                Times.Never);
            unitOfWork.Verify(instance => instance.Save(), Times.Never);
        }

        /// <summary>
        /// Verifies that returning a missing vehicle reports the expected error.
        /// </summary>
        /// <returns>Task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteReportsMissingVehicle()
        {
            var repository = new Mock<IVehicleRepository>();
            var customerRepository = new Mock<ICustomerRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            var outputPort = new Mock<IReturnVehicleOutputPort>();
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
            var useCase =
                provider.GetRequiredService<IUseCase<ReturnVehicleInput>>();

            await useCase.Execute(
                new ReturnVehicleInput(Guid.NewGuid(), Guid.NewGuid()));

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Be(VehicleUseCaseError.VehicleNotFound);
            unitOfWork.Verify(instance => instance.Save(), Times.Never);
        }

        /// <summary>
        /// Verifies that returning a vehicle requires an existing customer.
        /// </summary>
        /// <returns>Task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteReportsMissingCustomer()
        {
            var customerId = new CustomerId(Guid.NewGuid());
            var vehicle = CreateRentedVehicle(customerId);
            var repository = new Mock<IVehicleRepository>();
            var customerRepository = new Mock<ICustomerRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            var outputPort = new Mock<IReturnVehicleOutputPort>();
            UseCaseResult<VehicleOutput> result = null;
            repository
                .Setup(instance => instance.GetById(vehicle.Id))
                .ReturnsAsync(vehicle);
            customerRepository
                .Setup(instance => instance.ExistsAsync(customerId))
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
            var useCase =
                provider.GetRequiredService<IUseCase<ReturnVehicleInput>>();

            await useCase.Execute(
                new ReturnVehicleInput(vehicle.Id.Value, customerId.Value));

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Be(VehicleUseCaseError.CustomerNotFound);
            repository.Verify(
                instance => instance.TryReturn(
                    It.IsAny<Vehicle>(),
                    It.IsAny<CustomerId>()),
                Times.Never);
            unitOfWork.Verify(instance => instance.Save(), Times.Never);
        }

        private static Vehicle CreateRentedVehicle(CustomerId personId)
        {
            var vehicle = Vehicle.Create(
                VehicleId.New(),
                new Vin("WVWZZZ1JZXW000001"),
                new LicensePlate("1234ABC"),
                "Golf",
                new ManufactureDate(new DateOnly(2025, 1, 1)),
                new DateOnly(2026, 7, 5));
            vehicle.Rent(
                RentalId.New(),
                personId,
                new DateTimeOffset(2026, 7, 5, 10, 0, 0, TimeSpan.Zero));
            return vehicle;
        }
    }
}
