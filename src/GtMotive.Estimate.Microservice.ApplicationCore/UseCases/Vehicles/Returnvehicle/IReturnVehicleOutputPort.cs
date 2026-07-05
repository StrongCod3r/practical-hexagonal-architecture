namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.ReturnVehicle
{
    /// <summary>
    /// Output port for vehicle return.
    /// </summary>
    public interface IReturnVehicleOutputPort :
        IOutputPortStandard<UseCaseResult<VehicleOutput>>
    {
    }
}
