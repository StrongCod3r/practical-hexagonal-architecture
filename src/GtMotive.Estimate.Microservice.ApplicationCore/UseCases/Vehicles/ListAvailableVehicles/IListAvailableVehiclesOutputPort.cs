using System.Collections.Generic;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.ListAvailableVehicles
{
    /// <summary>
    /// Output port for the available-vehicles query.
    /// </summary>
    public interface IListAvailableVehiclesOutputPort :
        IOutputPortStandard<UseCaseResult<IReadOnlyCollection<VehicleOutput>>>
    {
    }
}
