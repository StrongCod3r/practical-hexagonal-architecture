using System.Collections.Generic;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.CreateVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.ListAvailableVehicles;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.RentVehicle;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicle.ReturnVehicle;

namespace GtMotive.Estimate.Microservice.FunctionalTests.Infrastructure
{
    internal sealed class TestVehicleOutputPort :
        ICreateVehicleOutputPort,
        IListAvailableVehiclesOutputPort,
        IRentVehicleOutputPort,
        IReturnVehicleOutputPort
    {
        public UseCaseResult<VehicleOutput> VehicleResult { get; private set; }

        public UseCaseResult<IReadOnlyCollection<VehicleOutput>> ListResult { get; private set; }

        public void StandardHandle(UseCaseResult<VehicleOutput> result)
        {
            VehicleResult = result;
        }

        public void StandardHandle(UseCaseResult<IReadOnlyCollection<VehicleOutput>> result)
        {
            ListResult = result;
        }
    }
}
