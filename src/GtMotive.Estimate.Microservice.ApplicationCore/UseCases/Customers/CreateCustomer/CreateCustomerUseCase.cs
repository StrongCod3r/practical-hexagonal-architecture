using System;
using System.Threading.Tasks;
using AutoMapper;
using GtMotive.Estimate.Microservice.Domain.Customers;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers.CreateCustomer
{
    /// <summary>
    /// Creates and persists a customer.
    /// </summary>
    public sealed class CreateCustomerUseCase : IUseCase<CreateCustomerInput>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICreateCustomerOutputPort _outputPort;
        private readonly IAppLogger<CreateCustomerUseCase> _appLogger;
        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateCustomerUseCase"/> class.
        /// </summary>
        /// <param name="customerRepository">Customer persistence port.</param>
        /// <param name="unitOfWork">Unit of work.</param>
        /// <param name="outputPort">Standard output port.</param>
        /// <param name="appLogger">Application logger.</param>
        /// <param name="mapper">Application mapper.</param>
        public CreateCustomerUseCase(
            ICustomerRepository customerRepository,
            IUnitOfWork unitOfWork,
            ICreateCustomerOutputPort outputPort,
            IAppLogger<CreateCustomerUseCase> appLogger,
            IMapper mapper)
        {
            ArgumentNullException.ThrowIfNull(customerRepository);
            ArgumentNullException.ThrowIfNull(unitOfWork);
            ArgumentNullException.ThrowIfNull(outputPort);
            ArgumentNullException.ThrowIfNull(appLogger);
            ArgumentNullException.ThrowIfNull(mapper);

            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
            _outputPort = outputPort;
            _appLogger = appLogger;
            _mapper = mapper;
        }

        /// <inheritdoc />
        public async Task Execute(CreateCustomerInput input)
        {
            ArgumentNullException.ThrowIfNull(input);
            _appLogger.LogDebug(
                "Creating customer. Document type: {DocumentType}",
                input.DocumentType);

            try
            {
                var customer = Customer.Create(
                    CustomerId.New(),
                    new CustomerName(input.Name),
                    new CustomerDocument(input.Document, input.DocumentType));

                var persistenceResult = await _customerRepository
                    .AddAsync(customer)
                    .ConfigureAwait(false);
                if (persistenceResult == CustomerPersistenceResult.CustomerDocumentAlreadyExists)
                {
                    _appLogger.LogWarning(
                        "Customer creation rejected because the document already exists. Document type: {DocumentType}",
                        customer.Document.Type);
                    _outputPort.StandardHandle(
                        CustomerUseCaseResults.Failure<CustomerOutput>(
                            CustomerDomainError.CustomerDocumentAlreadyExists,
                            "A customer with the same document is already registered."));
                    return;
                }

                await _unitOfWork.Save().ConfigureAwait(false);
                _outputPort.StandardHandle(
                    CustomerUseCaseResults.Success(
                        _mapper.Map<CustomerOutput>(customer)));
                _appLogger.LogInformation(
                    "Customer created. Customer: {CustomerId}",
                    customer.Id.Value);
            }
            catch (CustomerDomainException exception)
            {
                _appLogger.LogWarning(
                    "Customer creation validation failed. Error: {DomainError}, Message: {Message}",
                    exception.Error,
                    exception.Message);
                _outputPort.StandardHandle(
                    CustomerUseCaseResults.Failure<CustomerOutput>(
                        exception.Error,
                        exception.Message));
            }
        }
    }
}
