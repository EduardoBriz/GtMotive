using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.AggregateModels.Vehicles.ValueObjects;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases
{
    public interface ICreateVehicleOutputPort
    {
        Task StandardHandle(Guid id);

        Task BadRequest(string message);
    }
}