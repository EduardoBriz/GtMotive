using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.AggregateModels.Rentals.ValueObjects;
using GtMotive.Estimate.Microservice.Domain.AggregateModels.Vehicles.ValueObjects;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.Infrastructure.Repositories.InMemory;

public class InternalRentalRepository : IRentalRepository
{
    private readonly List<Rental> rentals = new();

    public Task Add(Rental rental)
    {
        this.rentals.Add(rental);
        return Task.CompletedTask;
    }

    public Task<Rental> GetRental(RentalId id) =>
        Task.FromResult(this.rentals.FirstOrDefault(x => x.Id.Value == id.Value));

    public Task<Rental> GetActiveByPerson(PersonId personId) =>
        Task.FromResult(this.rentals.FirstOrDefault(x => x.PersonId.Value == personId.Value && x.IsActive));

    public Task<Rental> GetActiveByVehicle(VehicleId vehicleId) =>
        Task.FromResult(this.rentals.FirstOrDefault(x => x.VehicleId.Value == vehicleId.Value && x.IsActive));

    public Task Update(Rental rental) => Task.CompletedTask;
}
