using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.ListAvailableVehicles;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Vehicles;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.ApplicationCore.Vehicles
{
    /// <summary>
    /// Unit tests for the available-vehicles use case.
    /// </summary>
    public sealed class ListAvailableVehiclesUseCaseTests
    {
        /// <summary>
        /// Verifies that available vehicles are ordered by license plate.
        /// </summary>
        /// <returns>Task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteReturnsVehiclesOrderedByLicensePlate()
        {
            var first = CreateVehicle("WVWZZZ1JZXW000001", "1000AAA");
            var second = CreateVehicle("WVWZZZ1JZXW000002", "2000BBB");
            var repository = new Mock<IVehicleRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            var outputPort = new Mock<IListAvailableVehiclesOutputPort>();
            UseCaseResult<IReadOnlyCollection<VehicleOutput>> result = null;
            repository
                .Setup(instance => instance.ListAvailable())
                .ReturnsAsync([second, first]);
            outputPort
                .Setup(instance => instance.StandardHandle(
                    It.IsAny<UseCaseResult<IReadOnlyCollection<VehicleOutput>>>()))
                .Callback<UseCaseResult<IReadOnlyCollection<VehicleOutput>>>(
                    value => result = value);
            var services = VehicleUseCaseTestServices.Create(
                repository.Object,
                unitOfWork.Object,
                new DateTimeOffset(2026, 7, 5, 10, 0, 0, TimeSpan.Zero));
            services.AddSingleton(outputPort.Object);
            await using var provider = services.BuildServiceProvider();
            var useCase =
                provider.GetRequiredService<IUseCase<ListAvailableVehiclesInput>>();

            await useCase.Execute(new ListAvailableVehiclesInput());

            result.IsSuccess.Should().BeTrue();
            result.Value.Should().SatisfyRespectively(
                item => item.LicensePlate.Should().Be("1000AAA"),
                item => item.LicensePlate.Should().Be("2000BBB"));
            unitOfWork.Verify(instance => instance.Save(), Times.Never);
        }

        private static Vehicle CreateVehicle(string vin, string licensePlate)
        {
            return Vehicle.Create(
                VehicleId.New(),
                new Vin(vin),
                new LicensePlate(licensePlate),
                "Model",
                new ManufactureDate(new DateOnly(2025, 1, 1)),
                new DateOnly(2026, 7, 5));
        }
    }
}
