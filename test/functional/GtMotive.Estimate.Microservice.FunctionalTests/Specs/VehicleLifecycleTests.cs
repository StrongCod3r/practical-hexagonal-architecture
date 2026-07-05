using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using GtMotive.Estimate.Microservice.ApplicationCore;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.CreateVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.ListAvailableVehicles;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.RentVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.ReturnVehicle;
using GtMotive.Estimate.Microservice.Domain.Customers;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.FunctionalTests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GtMotive.Estimate.Microservice.FunctionalTests.Specs
{
    /// <summary>
    /// Integrates vehicle use cases, domain rules and an in-memory secondary adapter.
    /// </summary>
    public sealed class VehicleLifecycleTests
    {
        /// <summary>
        /// Exercises the complete fleet lifecycle without the HTTP host.
        /// </summary>
        /// <returns>Task representing the asynchronous test.</returns>
        [Fact]
        public async Task CreateRentListAndReturnVehicle()
        {
            var services = new ServiceCollection();
            var outputPort = new TestVehicleOutputPort();
            var unitOfWork = new TestUnitOfWork();
            var customerRepository = new InMemoryCustomerRepository();
            var customerId = CustomerId.New();
            await customerRepository.AddAsync(
                Customer.Create(
                    customerId,
                    new CustomerName("Ada Lovelace"),
                    new CustomerDocument(
                        "12345678A",
                        CustomerDocumentType.Dni)));
            services.AddLogging();
            services.AddSingleton<IVehicleRepository, InMemoryVehicleRepository>();
            services.AddSingleton<ICustomerRepository>(customerRepository);
            services.AddSingleton<IUnitOfWork>(unitOfWork);
            services.AddSingleton(
                typeof(IAppLogger<>),
                typeof(TestAppLogger<>));
            services.AddSingleton<ICreateVehicleOutputPort>(outputPort);
            services.AddSingleton<IListAvailableVehiclesOutputPort>(outputPort);
            services.AddSingleton<IRentVehicleOutputPort>(outputPort);
            services.AddSingleton<IReturnVehicleOutputPort>(outputPort);
            services.AddUseCases();
            await using var provider = services.BuildServiceProvider();
            await using var scope = provider.CreateAsyncScope();
            var create = scope.ServiceProvider.GetRequiredService<IUseCase<CreateVehicleInput>>();
            var rent = scope.ServiceProvider.GetRequiredService<IUseCase<RentVehicleInput>>();
            var list = scope.ServiceProvider.GetRequiredService<IUseCase<ListAvailableVehiclesInput>>();
            var returnVehicle = scope.ServiceProvider.GetRequiredService<IUseCase<ReturnVehicleInput>>();
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            await create.Execute(
                new CreateVehicleInput(
                    "WVWZZZ1JZXW000001",
                    "1234ABC",
                    "Golf",
                    today.AddYears(-1)));
            outputPort.VehicleResult.IsSuccess.Should().BeTrue();
            var first = outputPort.VehicleResult.Value;

            await create.Execute(
                new CreateVehicleInput(
                    "WVWZZZ1JZXW000002",
                    "5678DEF",
                    "Polo",
                    today.AddYears(-2)));
            outputPort.VehicleResult.IsSuccess.Should().BeTrue();
            var second = outputPort.VehicleResult.Value;

            await rent.Execute(new RentVehicleInput(first.Id, customerId.Value));
            outputPort.VehicleResult.IsSuccess.Should().BeTrue();

            await rent.Execute(new RentVehicleInput(second.Id, customerId.Value));
            outputPort.VehicleResult.Error.Should().Be(VehicleUseCaseError.CustomerAlreadyHasRental);

            await list.Execute(new ListAvailableVehiclesInput());
            outputPort.ListResult.Value.Select(item => item.Id)
                .Should().Equal(second.Id);

            await returnVehicle.Execute(new ReturnVehicleInput(first.Id, customerId.Value));
            outputPort.VehicleResult.IsSuccess.Should().BeTrue();

            await list.Execute(new ListAvailableVehiclesInput());
            outputPort.ListResult.Value.Should().HaveCount(2);
            unitOfWork.SaveCount.Should().Be(4);
        }
    }
}
