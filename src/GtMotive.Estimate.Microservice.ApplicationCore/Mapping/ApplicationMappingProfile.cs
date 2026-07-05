using AutoMapper;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle;
using GtMotive.Estimate.Microservice.Domain.Customers;
using VehicleAggregate = GtMotive.Estimate.Microservice.Domain.Vehicles.Vehicle;

namespace GtMotive.Estimate.Microservice.ApplicationCore.Mapping
{
    /// <summary>
    /// Defines mappings from domain aggregates to application outputs.
    /// </summary>
    public sealed class ApplicationMappingProfile : Profile
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationMappingProfile"/> class.
        /// </summary>
        public ApplicationMappingProfile()
        {
            CreateMap<Customer, CustomerOutput>()
                .ForCtorParam(
                    nameof(CustomerOutput.Id),
                    options => options.MapFrom(customer => customer.Id.Value))
                .ForCtorParam(
                    nameof(CustomerOutput.Name),
                    options => options.MapFrom(customer => customer.Name.Value))
                .ForCtorParam(
                    nameof(CustomerOutput.DocumentId),
                    options => options.MapFrom(customer => customer.Document.Value))
                .ForCtorParam(
                    nameof(CustomerOutput.DocumentType),
                    options => options.MapFrom(customer => customer.Document.Type));

            CreateMap<VehicleAggregate, VehicleOutput>()
                .ForCtorParam(
                    nameof(VehicleOutput.Id),
                    options => options.MapFrom(vehicle => vehicle.Id.Value))
                .ForCtorParam(
                    nameof(VehicleOutput.Vin),
                    options => options.MapFrom(vehicle => vehicle.Vin.Value))
                .ForCtorParam(
                    nameof(VehicleOutput.LicensePlate),
                    options => options.MapFrom(vehicle => vehicle.LincesePlate.Value))
                .ForCtorParam(
                    nameof(VehicleOutput.Model),
                    options => options.MapFrom(vehicle => vehicle.Model))
                .ForCtorParam(
                    nameof(VehicleOutput.ManufactureDate),
                    options => options.MapFrom(vehicle => vehicle.ManufactureDate.Value))
                .ForCtorParam(
                    nameof(VehicleOutput.Available),
                    options => options.MapFrom(vehicle => vehicle.IsAvailable));
        }
    }
}
