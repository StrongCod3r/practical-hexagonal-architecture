using System.Threading.Tasks;
using FluentAssertions;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers.CreateCustomer;
using GtMotive.Estimate.Microservice.Domain.Customers;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using Moq;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.ApplicationCore.Customers
{
    /// <summary>
    /// Tests for <see cref="CreateCustomerUseCase"/>.
    /// </summary>
    public sealed class CreateCustomerUseCaseTests
    {
        /// <summary>
        /// Ensures a valid customer is persisted and sent to the output port.
        /// </summary>
        /// <returns>Task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteCreatesPersistsAndOutputsCustomer()
        {
            var repository = new Mock<ICustomerRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            var outputPort = new Mock<ICreateCustomerOutputPort>();
            var appLogger = new Mock<IAppLogger<CreateCustomerUseCase>>();
            var mapper = new Mock<AutoMapper.IMapper>();
            Customer persistedCustomer = null;
            CustomerUseCaseResult<CustomerOutput> result = null;

            repository
                .Setup(instance => instance.AddAsync(It.IsAny<Customer>()))
                .Callback<Customer>(customer => persistedCustomer = customer)
                .ReturnsAsync(CustomerPersistenceResult.Success);
            unitOfWork.Setup(instance => instance.Save()).ReturnsAsync(1);
            mapper
                .Setup(instance => instance.Map<CustomerOutput>(It.IsAny<Customer>()))
                .Returns(
                    (Customer customer) => new CustomerOutput(
                        customer.Id.Value,
                        customer.Name.Value,
                        customer.Document.Value,
                        customer.Document.Type));
            outputPort
                .Setup(instance => instance.StandardHandle(
                    It.IsAny<CustomerUseCaseResult<CustomerOutput>>()))
                .Callback<CustomerUseCaseResult<CustomerOutput>>(
                    value => result = value);

            var useCase = new CreateCustomerUseCase(
                repository.Object,
                unitOfWork.Object,
                outputPort.Object,
                appLogger.Object,
                mapper.Object);

            await useCase.Execute(
                new CreateCustomerInput(
                    "  Ada Lovelace  ",
                    " 12345678A ",
                    CustomerDocumentType.Dni));

            persistedCustomer.Should().NotBeNull();
            persistedCustomer.Name.Value.Should().Be("Ada Lovelace");
            persistedCustomer.Document.Value.Should().Be("12345678A");
            result.IsSuccess.Should().BeTrue();
            result.Value.Should().Be(
                new CustomerOutput(
                    persistedCustomer.Id.Value,
                    "Ada Lovelace",
                    "12345678A",
                    CustomerDocumentType.Dni));
            unitOfWork.Verify(instance => instance.Save(), Times.Once);
            outputPort.Verify(
                instance => instance.StandardHandle(
                    It.IsAny<CustomerUseCaseResult<CustomerOutput>>()),
                Times.Once);
        }

        /// <summary>
        /// Ensures a duplicated document is rejected without committing.
        /// </summary>
        /// <returns>Task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteRejectsDuplicatedCustomerDocument()
        {
            var repository = new Mock<ICustomerRepository>();
            var unitOfWork = new Mock<IUnitOfWork>();
            var outputPort = new Mock<ICreateCustomerOutputPort>();
            var appLogger = new Mock<IAppLogger<CreateCustomerUseCase>>();
            var mapper = new Mock<AutoMapper.IMapper>();
            CustomerUseCaseResult<CustomerOutput> result = null;

            repository
                .Setup(instance => instance.AddAsync(It.IsAny<Customer>()))
                .ReturnsAsync(CustomerPersistenceResult.CustomerDocumentAlreadyExists);
            outputPort
                .Setup(instance => instance.StandardHandle(
                    It.IsAny<CustomerUseCaseResult<CustomerOutput>>()))
                .Callback<CustomerUseCaseResult<CustomerOutput>>(
                    value => result = value);

            var useCase = new CreateCustomerUseCase(
                repository.Object,
                unitOfWork.Object,
                outputPort.Object,
                appLogger.Object,
                mapper.Object);

            await useCase.Execute(
                new CreateCustomerInput(
                    "Grace Hopper",
                    "12345678a",
                    CustomerDocumentType.Dni));

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Be(
                CustomerDomainError.CustomerDocumentAlreadyExists);
            unitOfWork.Verify(instance => instance.Save(), Times.Never);
        }
    }
}
