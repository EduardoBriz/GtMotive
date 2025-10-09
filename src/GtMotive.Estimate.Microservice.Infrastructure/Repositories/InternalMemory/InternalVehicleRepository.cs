using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.AggregateModels.Vehicles.ValueObjects;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.Infrastructure.Repositories.InMemory;

public class InternalVehicleRepository : IVehicleRepository
{
    private readonly List<Vehicle> vehicles = new();

    public Task Add(Vehicle vehicle)
    {
        this.vehicles.Add(vehicle);
        return Task.CompletedTask;
    }

    public Task<Vehicle> GetVehicle(VehicleId id)
        => Task.FromResult(this.vehicles.FirstOrDefault(v => v.Id.Value == id.Value));

    public Task<IReadOnlyList<Vehicle>> GetAvailable()
        => Task.FromResult((IReadOnlyList<Vehicle>)this.vehicles
            .Where(v => v.IsAvailable && !v.ManufactureDate.OlderThanYears(5))
            .ToList());

    public Task Update(Vehicle vehicle) => Task.CompletedTask;
}
