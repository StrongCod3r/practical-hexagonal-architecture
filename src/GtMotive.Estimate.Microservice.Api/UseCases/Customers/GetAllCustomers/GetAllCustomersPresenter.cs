using System;
using System.Collections.Generic;
using AutoMapper;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers.GetAllCustomers;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Customers.GetAllCustomers
{
    public sealed class GetAllCustomersPresenter(IMapper mapper) : IWebApiPresenter, IGetAllCustomersOutputPort
    {
        public IActionResult ActionResult { get; private set; }

        public void StandardHandle(
            CustomerUseCaseResult<IReadOnlyCollection<CustomerOutput>> result)
        {
            ArgumentNullException.ThrowIfNull(result);

            ActionResult = result.IsSuccess
                ? new OkObjectResult(
                    mapper.Map<IReadOnlyCollection<CustomerResponse>>(result.Value))
                : new BadRequestObjectResult(result.Message);
        }
    }
}
