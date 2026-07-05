using System;
using AutoMapper;
using FluentAssertions;
using GtMotive.Estimate.Microservice.Api.Mapping;
using GtMotive.Estimate.Microservice.Api.UseCases.Customers;
using GtMotive.Estimate.Microservice.Api.UseCases.Vehicles;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle;
using GtMotive.Estimate.Microservice.Domain.Customers;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.Api.Mapping
{
    /// <summary>
    /// Unit tests for the API mapping profile.
    /// </summary>
    public sealed class ConfigProfileTests
    {
        /// <summary>
        /// Verifies that customer application output maps to the HTTP response.
        /// </summary>
        [Fact]
        public void CustomerOutputMapsToCustomerResponse()
        {
            using var provider = CreateServiceProvider();
            var mapper = provider.GetRequiredService<IMapper>();
            var output = new CustomerOutput(
                Guid.NewGuid(),
                "Ada Lovelace",
                "12345678A",
                CustomerDocumentType.Dni);

            mapper.ConfigurationProvider.AssertConfigurationIsValid();
            var response = mapper.Map<CustomerResponse>(output);

            response.Should().BeEquivalentTo(output);
        }

        /// <summary>
        /// Verifies that vehicle application output maps to the HTTP response.
        /// </summary>
        [Fact]
        public void VehicleOutputMapsToVehicleResponse()
        {
            using var provider = CreateServiceProvider();
            var mapper = provider.GetRequiredService<IMapper>();
            var output = new VehicleOutput(
                Guid.NewGuid(),
                "WVWZZZ1JZXW000001",
                "1234ABC",
                "Golf",
                new DateOnly(2025, 1, 1),
                true);

            mapper.ConfigurationProvider.AssertConfigurationIsValid();
            var response = mapper.Map<VehicleResponse>(output);

            response.Should().BeEquivalentTo(output);
        }

        private static ServiceProvider CreateServiceProvider()
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddAutoMapper(
                configuration => configuration.AddProfile<ConfigProfile>());
            return services.BuildServiceProvider();
        }
    }
}
