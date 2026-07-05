using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.CreateVehicle;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.CreateVehicle
{
    /// <summary>
    /// Adapts a create-vehicle HTTP request to its use case.
    /// </summary>
    public sealed class CreateVehicleRequestHandler(
        IUseCase<CreateVehicleInput> useCase,
        CreateVehiclePresenter presenter)
        : IRequestHandler<CreateVehicleRequest, IWebApiPresenter>
    {
        /// <inheritdoc />
        public async Task<IWebApiPresenter> Handle(
            CreateVehicleRequest request,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            await useCase.Execute(
                new CreateVehicleInput(
                    request.Vin,
                    request.LicensePlate,
                    request.Model,
                    request.ManufactureDate!.Value));

            return presenter;
        }
    }
}
