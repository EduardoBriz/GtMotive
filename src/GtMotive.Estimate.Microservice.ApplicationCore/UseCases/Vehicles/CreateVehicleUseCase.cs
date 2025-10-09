using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.DTOs;
using GtMotive.Estimate.Microservice.Domain.AggregateModels.Vehicles.ValueObjects;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Enums;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles
{
    public sealed class CreateVehicleUseCase
    {
        private readonly IVehicleRepository vehicles;
        private readonly IUnitOfWork uow;

        public CreateVehicleUseCase(IVehicleRepository vehicles, IUnitOfWork uow)
        {
            this.vehicles = vehicles ?? throw new ArgumentNullException(nameof(vehicles));
            this.uow = uow ?? throw new ArgumentNullException(nameof(uow));
        }

        public async Task Execute(CreateVehicleInput input, ICreateVehicleOutputPort output)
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
                Vehicle vehicle = input.Type switch
                {
                    VehicleType.Car => new Car(
                        new VehicleId(Guid.NewGuid()),
                        new Plate(input.Plate),
                        new ManufactureDate(input.ManufactureDate)),

                    VehicleType.Van => new Van(
                        new VehicleId(Guid.NewGuid()),
                        new Plate(input.Plate),
                        new ManufactureDate(input.ManufactureDate)),

                    _ => throw new ArgumentOutOfRangeException(
                        nameof(input),
                        $"Unsupported vehicle type: {input.Type}"),
                };

                await this.vehicles.Add(vehicle).ConfigureAwait(false);
                await this.uow.Save().ConfigureAwait(false);

                await output.StandardHandle(vehicle.Id.Value).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                await output.BadRequest(ex.Message).ConfigureAwait(false);
            }
        }
    }
}
