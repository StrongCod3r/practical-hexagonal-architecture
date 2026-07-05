using AutoMapper;
using GtMotive.Estimate.Microservice.Api.UseCases.Customers;
using GtMotive.Estimate.Microservice.Api.UseCases.Vehicles;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle;

namespace GtMotive.Estimate.Microservice.Api.Mapping
{
    public sealed class ConfigProfile : Profile
    {
        public ConfigProfile()
        {
            // Customers
            CreateMap<CustomerOutput, CustomerResponse>();

            // Vehicles
            CreateMap<VehicleOutput, VehicleResponse>();
        }
    }
}
