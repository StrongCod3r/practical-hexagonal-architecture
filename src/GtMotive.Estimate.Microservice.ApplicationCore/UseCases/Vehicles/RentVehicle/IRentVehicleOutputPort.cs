namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.RentVehicle
{
    /// <summary>
    /// Output port for vehicle rental.
    /// </summary>
    public interface IRentVehicleOutputPort :
        IOutputPortStandard<UseCaseResult<VehicleOutput>>
    {
    }
}
