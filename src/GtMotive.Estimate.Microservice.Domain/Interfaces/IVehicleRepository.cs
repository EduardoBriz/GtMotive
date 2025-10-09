using System.Collections.Generic;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.AggregateModels.Vehicles.ValueObjects;
using GtMotive.Estimate.Microservice.Domain.Entities;

namespace GtMotive.Estimate.Microservice.Domain.Interfaces
{
    public interface IVehicleRepository
    {
        Task Add(Vehicle vehicle);

        Task<Vehicle> GetVehicle(VehicleId id);

        Task<IReadOnlyList<Vehicle>> GetAvailable();

        Task Update(Vehicle vehicle);
    }
}
