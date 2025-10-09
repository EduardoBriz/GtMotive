using GtMotive.Estimate.Microservice.Domain.AggregateModels.Vehicles.ValueObjects;
using GtMotive.Estimate.Microservice.Domain.Enums;

namespace GtMotive.Estimate.Microservice.Domain.Entities;

public sealed class Car : Vehicle
{
    private Car()
    {
    }

    public Car(VehicleId id, Plate plate, ManufactureDate manufactureDate)
        : base(id, plate, manufactureDate, VehicleType.Car)
    {
    }
}
