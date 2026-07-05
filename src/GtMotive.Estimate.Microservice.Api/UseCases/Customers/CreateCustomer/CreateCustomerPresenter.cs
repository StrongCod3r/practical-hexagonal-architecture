using System;
using AutoMapper;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers.CreateCustomer;
using GtMotive.Estimate.Microservice.Domain.Customers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Customers.CreateCustomer
{
    public sealed class CreateCustomerPresenter(
        IMapper mapper,
        IHttpContextAccessor httpContextAccessor) : IWebApiPresenter, ICreateCustomerOutputPort
    {
        public IActionResult ActionResult { get; private set; }

        public void StandardHandle(CustomerUseCaseResult<CustomerOutput> result)
        {
            ArgumentNullException.ThrowIfNull(result);

            if (result.IsSuccess)
            {
                var viewModel = mapper.Map<CustomerResponse>(result.Value);
                ActionResult = new CreatedAtRouteResult(
                    "GetCustomers",
                    routeValues: null,
                    viewModel);
                return;
            }

            var isConflict =
                result.Error == CustomerDomainError.CustomerDocumentAlreadyExists;
            var status = isConflict
                ? StatusCodes.Status409Conflict
                : StatusCodes.Status400BadRequest;
            var code = isConflict
                ? "customer_document_already_exists"
                : "invalid_customer";
            var context = httpContextAccessor.HttpContext;
            var problem = new ProblemDetails
            {
                Type = $"https://example.net/problems/{code.Replace('_', '-')}",
                Title = isConflict ? "Business conflict" : "Invalid request",
                Status = status,
                Detail = result.Message,
                Instance = context?.Request.Path,
            };
            problem.Extensions["code"] = code;
            problem.Extensions["traceId"] = context?.TraceIdentifier;
            ActionResult = new ObjectResult(problem) { StatusCode = status };
        }
    }
}
