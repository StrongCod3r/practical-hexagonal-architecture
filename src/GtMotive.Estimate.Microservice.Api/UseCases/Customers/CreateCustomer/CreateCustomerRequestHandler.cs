using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers.CreateCustomer;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Customers.CreateCustomer
{
    public sealed class CreateCustomerRequestHandler(
        IUseCase<CreateCustomerInput> useCase,
        CreateCustomerPresenter presenter)
        : IRequestHandler<CreateCustomerRequest, IWebApiPresenter>
    {
        public async Task<IWebApiPresenter> Handle(
            CreateCustomerRequest request,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            await useCase.Execute(
                new CreateCustomerInput(
                    request.Name,
                    request.DocumentId,
                    request.DocumentType!.Value));

            return presenter;
        }
    }
}
