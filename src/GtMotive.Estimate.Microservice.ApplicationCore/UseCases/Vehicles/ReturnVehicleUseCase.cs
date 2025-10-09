using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.DTOs;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.Domain.AggregateModels.Rentals.ValueObjects;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Rentals;

public sealed class ReturnVehicleUseCase
{
    private readonly IRentalRepository rentals;
    private readonly IVehicleRepository vehicles;
    private readonly IUnitOfWork uow;

    public ReturnVehicleUseCase(IRentalRepository rentals, IVehicleRepository vehicles, IUnitOfWork uow)
    {
        this.rentals = rentals;
        this.vehicles = vehicles;
        this.uow = uow;
    }

    public async Task Execute(ReturnVehicleInput input, IReturnVehicleOutputPort output)
    {
        if (output is null)
        {
            throw new ArgumentNullException(nameof(output));
        }

        if (input is null)
        {
            await output.BadRequest("Input is null.").ConfigureAwait(false);
            return;
        }

        try
        {
            var rental = await this.rentals.GetRental(new RentalId(input.RentalId)).ConfigureAwait(false);

            if (rental is null)
            {
                await output.NotFound("Rental not found.").ConfigureAwait(false);
                return;
            }

            var vehicle = await this.vehicles.GetVehicle(rental.VehicleId).ConfigureAwait(false);
            if (vehicle is null)
            {
                await output.NotFound("Vehicle not found.").ConfigureAwait(false);
                return;
            }

            rental.Close();
            vehicle.Returned();

            await this.rentals.Update(rental).ConfigureAwait(false);
            await this.vehicles.Update(vehicle).ConfigureAwait(false);
            await this.uow.Save().ConfigureAwait(false);

            await output.StandardHandle().ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            await output.BadRequest(ex.Message).ConfigureAwait(false);
        }
    }
}
