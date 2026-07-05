namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers.CreateCustomer
{
    /// <summary>
    /// Creates a customer output port.
    /// </summary>
    public interface ICreateCustomerOutputPort :
        IOutputPortStandard<CustomerUseCaseResult<CustomerOutput>>
    {
    }
}
