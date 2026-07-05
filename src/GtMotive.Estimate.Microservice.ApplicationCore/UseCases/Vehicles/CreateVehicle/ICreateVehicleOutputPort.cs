namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.CreateVehicle
{
    /// <summary>
    /// Output port for vehicle creation.
    /// </summary>
    public interface ICreateVehicleOutputPort :
        IOutputPortStandard<UseCaseResult<VehicleOutput>>
    {
    }
}
