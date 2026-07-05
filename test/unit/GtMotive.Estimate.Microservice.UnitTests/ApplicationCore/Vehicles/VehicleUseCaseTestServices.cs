using System;
using GtMotive.Estimate.Microservice.ApplicationCore;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.UnitTests.TestDoubles;
using Microsoft.Extensions.DependencyInjection;

namespace GtMotive.Estimate.Microservice.UnitTests.ApplicationCore.Vehicles
{
    internal static class VehicleUseCaseTestServices
    {
        public static IServiceCollection Create(
            IVehicleRepository repository,
            IUnitOfWork unitOfWork,
            DateTimeOffset utcNow,
            ICustomerRepository customerRepository = null)
        {
            var services = new ServiceCollection()
                .AddLogging()
                .AddUseCases()
                .AddSingleton(repository)
                .AddSingleton(unitOfWork)
                .AddSingleton<TimeProvider>(new FixedTimeProvider(utcNow))
                .AddSingleton(typeof(IAppLogger<>), typeof(NoOpAppLogger<>));

            if (customerRepository is not null)
            {
                services.AddSingleton(customerRepository);
            }

            return services;
        }
    }
}
