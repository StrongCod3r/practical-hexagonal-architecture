using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.ListAvailableVehicles
{
    /// <summary>
    /// Requests all available fleet vehicles.
    /// </summary>
    public sealed record ListAvailableVehiclesRequest : IRequest<IWebApiPresenter>;
}
