using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.AggregateModels.Rentals.ValueObjects;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases;

public interface IRentVehicleOutputPort
{
    Task StandardHandle(RentalId rentalId);

    Task BadRequest(string message);

    Task NotFound(string message);
}