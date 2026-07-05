using GtMotive.Estimate.Microservice.Api.Mapping;
using GtMotive.Estimate.Microservice.Api.UseCases.Customers.CreateCustomer;
using GtMotive.Estimate.Microservice.Api.UseCases.Customers.GetAllCustomers;
using GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.CreateVehicle;
using GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.ListAvailableVehicles;
using GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.Rentvehicle;
using GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.ReturnVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers.CreateCustomer;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers.GetAllCustomers;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.CreateVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.ListAvailableVehicles;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.RentVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.ReturnVehicle;
using Microsoft.Extensions.DependencyInjection;

namespace GtMotive.Estimate.Microservice.Api.DependencyInjection
{
    public static class UserInterfaceExtensions
    {
        public static IServiceCollection AddPresenters(this IServiceCollection services)
        {
            // Mapper config
            services.AddAutoMapper(cfg => cfg.AddProfile<ConfigProfile>());

            // Customers
            services.AddPresenter<CreateCustomerPresenter, ICreateCustomerOutputPort>();
            services.AddPresenter<GetAllCustomersPresenter, IGetAllCustomersOutputPort>();

            // Vehicles
            services.AddHttpContextAccessor();
            services.AddPresenter<CreateVehiclePresenter, ICreateVehicleOutputPort>();
            services.AddPresenter<ListAvailableVehiclesPresenter, IListAvailableVehiclesOutputPort>();
            services.AddPresenter<RentVehiclePresenter, IRentVehicleOutputPort>();
            services.AddPresenter<ReturnVehiclePresenter, IReturnVehicleOutputPort>();

            return services;
        }

        /// <summary>
        /// Extension allow add presenter in services.
        /// </summary>
        /// <typeparam name="TPresenter">Presenter.</typeparam>
        /// <typeparam name="TOutputPort">OutputPort.</typeparam>
        /// <param name="services">Service name.</param>
        private static IServiceCollection AddPresenter<TPresenter, TOutputPort>(this IServiceCollection services)
            where TPresenter : class, TOutputPort
            where TOutputPort : class
        {
            services.AddScoped<TPresenter>();
            services.AddScoped<TOutputPort>(sp => sp.GetRequiredService<TPresenter>());
            return services;
        }
    }
}
