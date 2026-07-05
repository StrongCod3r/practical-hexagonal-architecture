using System;
using System.Threading.Tasks;
using FluentAssertions;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.CreateVehicle;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.ApplicationCore.Vehicles
{
    /// <summary>
    /// Unit tests for the create-vehicle use case.
    /// </summary>
    public sealed class CreateVehicleUseCaseTests
    {
        private static readonly DateTimeOffset UtcNow =
            new(2026, 7, 5, 10, 0, 0, TimeSpan.Zero);

        /// <summary>
        /// Verifies that a valid vehicle is persisted and committed.
        /// </summary>
        /// <returns>Task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecutePersistsValidVehicle()
        {
            var repository = new Mock<IVehicleRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            var outputPort = new Mock<ICreateVehicleOutputPort>();
            UseCaseResult<VehicleOutput> result = null;
            repository
                .Setup(instance => instance.Add(It.IsAny<Vehicle>()))
                .ReturnsAsync(VehiclePersistenceResult.Success);
            unitOfWork.Setup(instance => instance.Save()).ReturnsAsync(1);
            outputPort
                .Setup(instance => instance.StandardHandle(
                    It.IsAny<UseCaseResult<VehicleOutput>>()))
                .Callback<UseCaseResult<VehicleOutput>>(value => result = value);
            var services = VehicleUseCaseTestServices.Create(
                repository.Object,
                unitOfWork.Object,
                UtcNow);
            services.AddSingleton(outputPort.Object);
            await using var provider = services.BuildServiceProvider();
            var useCase = provider.GetRequiredService<IUseCase<CreateVehicleInput>>();

            await useCase.Execute(
                new CreateVehicleInput(
                    "WVWZZZ1JZXW000001",
                    "1234ABC",
                    "Golf",
                    new DateOnly(2025, 7, 5)));

            result.IsSuccess.Should().BeTrue();
            result.Value.Available.Should().BeTrue();
            unitOfWork.Verify(instance => instance.Save(), Times.Once);
        }

        /// <summary>
        /// Verifies that an old vehicle is rejected before persistence.
        /// </summary>
        /// <returns>Task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteRejectsVehicleOlderThanFiveYears()
        {
            var repository = new Mock<IVehicleRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            var outputPort = new Mock<ICreateVehicleOutputPort>();
            UseCaseResult<VehicleOutput> result = null;
            outputPort
                .Setup(instance => instance.StandardHandle(
                    It.IsAny<UseCaseResult<VehicleOutput>>()))
                .Callback<UseCaseResult<VehicleOutput>>(value => result = value);
            var services = VehicleUseCaseTestServices.Create(
                repository.Object,
                unitOfWork.Object,
                UtcNow);
            services.AddSingleton(outputPort.Object);
            await using var provider = services.BuildServiceProvider();
            var useCase = provider.GetRequiredService<IUseCase<CreateVehicleInput>>();

            await useCase.Execute(
                new CreateVehicleInput(
                    "WVWZZZ1JZXW000001",
                    "1234ABC",
                    "Golf",
                    new DateOnly(2021, 7, 4)));

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Be(VehicleUseCaseError.InvalidRequest);
            repository.Verify(
                instance => instance.Add(It.IsAny<Vehicle>()),
                Times.Never);
            unitOfWork.Verify(instance => instance.Save(), Times.Never);
        }

        /// <summary>
        /// Verifies that a duplicated VIN is returned as a business conflict.
        /// </summary>
        /// <returns>Task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteReportsDuplicatedVin()
        {
            var repository = new Mock<IVehicleRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            var outputPort = new Mock<ICreateVehicleOutputPort>();
            UseCaseResult<VehicleOutput> result = null;
            repository
                .Setup(instance => instance.Add(It.IsAny<Vehicle>()))
                .ReturnsAsync(VehiclePersistenceResult.VinAlreadyExists);
            outputPort
                .Setup(instance => instance.StandardHandle(
                    It.IsAny<UseCaseResult<VehicleOutput>>()))
                .Callback<UseCaseResult<VehicleOutput>>(value => result = value);
            var services = VehicleUseCaseTestServices.Create(
                repository.Object,
                unitOfWork.Object,
                UtcNow);
            services.AddSingleton(outputPort.Object);
            await using var provider = services.BuildServiceProvider();
            var useCase = provider.GetRequiredService<IUseCase<CreateVehicleInput>>();

            await useCase.Execute(
                new CreateVehicleInput(
                    "WVWZZZ1JZXW000001",
                    "1234ABC",
                    "Golf",
                    new DateOnly(2025, 7, 5)));

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Be(VehicleUseCaseError.VinAlreadyExists);
            unitOfWork.Verify(instance => instance.Save(), Times.Never);
        }
    }
}
