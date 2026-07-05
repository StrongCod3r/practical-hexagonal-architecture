using System.Collections.Generic;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Customers.GetAllCustomers
{
    /// <summary>
    /// Output port of get all customers.
    /// </summary>
    public interface IGetAllCustomersOutputPort :
        IOutputPortStandard<CustomerUseCaseResult<IReadOnlyCollection<CustomerOutput>>>
    {
    }
}
