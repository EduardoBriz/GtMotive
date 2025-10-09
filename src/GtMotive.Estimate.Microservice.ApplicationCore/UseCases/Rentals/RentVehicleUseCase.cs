using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.DTOs;
using GtMotive.Estimate.Microservice.Domain.AggregateModels.Rentals.ValueObjects;
using GtMotive.Estimate.Microservice.Domain.AggregateModels.Vehicles.ValueObjects;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Domain.Services;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Rentals;

public sealed class RentVehicleUseCase
{
    private readonly IVehicleRepository vehicles;
    private readonly IRentalRepository rentals;
    private readonly IUnitOfWork uow;
    private readonly RentalService policy;

    public RentVehicleUseCase(IVehicleRepository vehicles, IRentalRepository rentals, IUnitOfWork uow)
    {
        this.vehicles = vehicles;
        this.rentals = rentals;
        this.uow = uow;
        this.policy = new RentalService(rentals);
    }

    public async Task Execute(RentVehicleInput input, IRentVehicleOutputPort output)
    {
        if (output is null)
        {
            throw new ArgumentNullException(nameof(output));
        }

        if (input is null)
        {
            await output.BadRequest("Input cannot be null.").ConfigureAwait(false);
            return;
        }

        try
        {
            var vehicleId = new VehicleId(input.VehicleId);
            var personId = new PersonId(input.PersonId);

            await this.policy.EnsurePersonCanRent(personId).ConfigureAwait(false);

            var vehicle = await this.vehicles.GetVehicle(vehicleId).ConfigureAwait(false);
            if (vehicle is null)
            {
                await output.NotFound("Vehicle not found.").ConfigureAwait(false);
                return;
            }

            if (!vehicle.IsAvailable)
            {
                await output.BadRequest("Vehicle not available.").ConfigureAwait(false);
                return;
            }

            vehicle.Rent();
            var rental = Rental.Start(vehicleId, personId);

            await this.rentals.Add(rental).ConfigureAwait(false);
            await this.vehicles.Update(vehicle).ConfigureAwait(false);
            await this.uow.Save().ConfigureAwait(false);

            await output.StandardHandle(rental.Id).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            await output.BadRequest(ex.Message).ConfigureAwait(false);
        }
    }
}
