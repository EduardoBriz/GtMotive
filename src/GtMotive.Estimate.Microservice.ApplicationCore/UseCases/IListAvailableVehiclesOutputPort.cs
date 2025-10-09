using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases
{
    public interface IListAvailableVehiclesOutputPort
    {
        Task StandardHandle(IEnumerable<ListAvailableVehiclesOutput.VehicleModel> vehicles);

        Task BadRequest(string message);
    }

    public sealed record VehicleModel(Guid Id, string Plate, DateTime ManufactureDate, string Type);
}
