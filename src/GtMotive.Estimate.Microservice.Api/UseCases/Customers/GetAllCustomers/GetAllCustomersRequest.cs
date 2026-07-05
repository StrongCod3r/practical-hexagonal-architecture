using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Customers.GetAllCustomers
{
    public sealed record GetAllCustomersRequest : IRequest<IWebApiPresenter>;
}
