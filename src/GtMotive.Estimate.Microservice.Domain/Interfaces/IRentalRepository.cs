using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.AggregateModels.Rentals.ValueObjects;
using GtMotive.Estimate.Microservice.Domain.AggregateModels.Vehicles.ValueObjects;
using GtMotive.Estimate.Microservice.Domain.Entities;

namespace GtMotive.Estimate.Microservice.Domain.Interfaces
{
    public interface IRentalRepository
    {
        Task Add(Rental rental);

        Task<Rental> GetRental(RentalId id);

        Task<Rental> GetActiveByPerson(PersonId personId);

        Task<Rental> GetActiveByVehicle(VehicleId vehicleId);

        Task Update(Rental rental);
    }
}
