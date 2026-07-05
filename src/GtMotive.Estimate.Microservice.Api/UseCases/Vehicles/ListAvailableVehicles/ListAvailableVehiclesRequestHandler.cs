using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.ListAvailableVehicles;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.ListAvailableVehicles
{
    /// <summary>
    /// Adapts an available-vehicles HTTP request to its use case.
    /// </summary>
    public sealed class ListAvailableVehiclesRequestHandler(
        IUseCase<ListAvailableVehiclesInput> useCase,
        ListAvailableVehiclesPresenter presenter)
        : IRequestHandler<ListAvailableVehiclesRequest, IWebApiPresenter>
    {
        /// <inheritdoc />
        public async Task<IWebApiPresenter> Handle(
            ListAvailableVehiclesRequest request,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            await useCase.Execute(new ListAvailableVehiclesInput());

            return presenter;
        }
    }
}
