using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers.GetAllCustomers
{
    /// <summary>
    /// Get all customers.
    /// </summary>
    public sealed class GetAllCustomersUseCase : IUseCase<GetAllCustomersInput>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IGetAllCustomersOutputPort _outputPort;
        private readonly IAppLogger<GetAllCustomersUseCase> _appLogger;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAllCustomersUseCase"/> class.
        /// </summary>
        /// <param name="customerRepository">Customer persistence port.</param>
        /// <param name="outputPort">Standard output port.</param>
        /// <param name="appLogger">Application logger.</param>
        /// <param name="mapper">Application mapper.</param>
        public GetAllCustomersUseCase(
            ICustomerRepository customerRepository,
            IGetAllCustomersOutputPort outputPort,
            IAppLogger<GetAllCustomersUseCase> appLogger,
            IMapper mapper)
        {
            ArgumentNullException.ThrowIfNull(customerRepository);
            ArgumentNullException.ThrowIfNull(outputPort);
            ArgumentNullException.ThrowIfNull(appLogger);
            ArgumentNullException.ThrowIfNull(mapper);

            _customerRepository = customerRepository;
            _outputPort = outputPort;
            _appLogger = appLogger;
            _mapper = mapper;
        }

        /// <inheritdoc />
        public async Task Execute(GetAllCustomersInput input)
        {
            ArgumentNullException.ThrowIfNull(input);
            _appLogger.LogDebug("Listing customers.");

            var customers = await _customerRepository.GetAllAsync().ConfigureAwait(false);
            var customerModels = _mapper.Map<CustomerOutput[]>(customers);

            _outputPort.StandardHandle(
                CustomerUseCaseResults.Success<IReadOnlyCollection<CustomerOutput>>(
                    customerModels));
            _appLogger.LogInformation(
                "Customers listed. Count: {CustomerCount}",
                customerModels.Length);
        }
    }
}
