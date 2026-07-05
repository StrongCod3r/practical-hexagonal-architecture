using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases.Customers;
using GtMotive.Estimate.Microservice.Api.UseCases.Customers.CreateCustomer;
using GtMotive.Estimate.Microservice.Api.UseCases.Customers.GetAllCustomers;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Controllers
{
    [ApiController]
    [Route("api/v1/customers")]
    public sealed class CustomersController(
        IMediator mediator,
        IAppLogger<CustomersController> appLogger) : ControllerBase
    {
        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] CreateCustomerRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            appLogger.LogDebug(
                "Entering customer creation. Document type: {DocumentType}",
                request.DocumentType);

            var presenter = await mediator.Send(request);
            return presenter.ActionResult;
        }

        [HttpGet(Name = "GetCustomers")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IReadOnlyCollection<CustomerResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            appLogger.LogDebug("Entering customer list.");

            var presenter = await mediator.Send(new GetAllCustomersRequest());
            return presenter.ActionResult;
        }
    }
}
