using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles
{
    public static class ListAvailableVehiclesOutput
    {
        public sealed record VehicleModel(Guid Id, string Plate, DateTime ManufactureDate, string Type);
    }
}
