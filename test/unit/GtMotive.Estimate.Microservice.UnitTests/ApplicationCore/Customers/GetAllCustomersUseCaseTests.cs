using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers.GetAllCustomers;
using GtMotive.Estimate.Microservice.Domain.Customers;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using Moq;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.ApplicationCore.Customers
{
    /// <summary>
    /// Tests for <see cref="GetAllCustomersUseCase"/>.
    /// </summary>
    public sealed class GetAllCustomersUseCaseTests
    {
        /// <summary>
        /// Ensures persisted customers are projected and sent to the output port.
        /// </summary>
        /// <returns>Task representing the asynchronous test.</returns>
        [Fact]
        public async Task ExecuteReturnsAllCustomers()
        {
            var firstCustomer = Customer.Create(
                new CustomerId(Guid.NewGuid()),
                new CustomerName("Ada Lovelace"),
                new CustomerDocument("12345678A", CustomerDocumentType.Dni));
            var secondCustomer = Customer.Create(
                new CustomerId(Guid.NewGuid()),
                new CustomerName("Grace Hopper"),
                new CustomerDocument("X1234567L", CustomerDocumentType.Nie));
            var repository = new Mock<ICustomerRepository>();
            var outputPort = new Mock<IGetAllCustomersOutputPort>();
            var appLogger = new Mock<IAppLogger<GetAllCustomersUseCase>>();
            var mapper = new Mock<AutoMapper.IMapper>();
            CustomerUseCaseResult<IReadOnlyCollection<CustomerOutput>> result = null;

            repository
                .Setup(instance => instance.GetAllAsync())
                .ReturnsAsync([firstCustomer, secondCustomer]);
            mapper
                .Setup(instance => instance.Map<CustomerOutput[]>(It.IsAny<object>()))
                .Returns(
                    [
                        new CustomerOutput(
                            firstCustomer.Id.Value,
                            firstCustomer.Name.Value,
                            firstCustomer.Document.Value,
                            firstCustomer.Document.Type),
                        new CustomerOutput(
                            secondCustomer.Id.Value,
                            secondCustomer.Name.Value,
                            secondCustomer.Document.Value,
                            secondCustomer.Document.Type),
                    ]);
            outputPort
                .Setup(instance => instance.StandardHandle(
                    It.IsAny<CustomerUseCaseResult<IReadOnlyCollection<CustomerOutput>>>()))
                .Callback<CustomerUseCaseResult<IReadOnlyCollection<CustomerOutput>>>(
                    value => result = value);

            var useCase = new GetAllCustomersUseCase(
                repository.Object,
                outputPort.Object,
                appLogger.Object,
                mapper.Object);

            await useCase.Execute(new GetAllCustomersInput());

            result.IsSuccess.Should().BeTrue();
            result.Value.Should().BeEquivalentTo(
                [
                    new
                    {
                        Id = firstCustomer.Id.Value,
                        Name = "Ada Lovelace",
                        DocumentId = "12345678A",
                        DocumentType = CustomerDocumentType.Dni,
                    },
                    new
                    {
                        Id = secondCustomer.Id.Value,
                        Name = "Grace Hopper",
                        DocumentId = "X1234567L",
                        DocumentType = CustomerDocumentType.Nie,
                    },
                ]);
            outputPort.Verify(
                instance => instance.StandardHandle(
                    It.IsAny<CustomerUseCaseResult<IReadOnlyCollection<CustomerOutput>>>()),
                Times.Once);
        }
    }
}
