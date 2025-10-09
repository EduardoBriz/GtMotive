using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using GtMotive.Estimate.Microservice.ApplicationCore.DTOs;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles;
using GtMotive.Estimate.Microservice.Domain.AggregateModels.Vehicles.ValueObjects;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Infrastructure.UnitOfWork;
using Xunit;

namespace GtMotive.Estimate.Microservice.FunctionalTests;

public sealed class CreateVehicleUseCaseFunctionalTests
{
    [Fact]
    public async Task ExecuteShouldPersistVehicleAndReturnCreatedId()
    {
        var repo = new InMemoryVehicleRepositoryFake();
        var uow = new NoopUnitOfWork();
        var useCase = new CreateVehicleUseCase(repo, uow);
        var output = new CaptureCreateOutputPort();

        var input = new CreateVehicleInput(
            Plate: "TEST-123",
            ManufactureDate: new DateTime(2022, 05, 12),
            Type: Domain.Enums.VehicleType.Car);

        await useCase.Execute(input, output).ConfigureAwait(false);

        output.CreatedId.Should().NotBeNull();

        var stored = await repo.GetVehicle(new VehicleId(output.CreatedId!.Value)).ConfigureAwait(false);
        stored.Should().NotBeNull();
        stored!.Plate.Value.Should().Be("TEST-123");
        stored.Type.Should().Be(Domain.Enums.VehicleType.Car);
        stored.IsAvailable.Should().BeTrue();
    }

    private sealed class CaptureCreateOutputPort : ICreateVehicleOutputPort
    {
        public Guid? CreatedId { get; private set; }

        public string Error { get; private set; }

        public Task StandardHandle(Guid id)
        {
            this.CreatedId = id;
            return Task.CompletedTask;
        }

        public Task BadRequest(string message)
        {
            this.Error = message;
            return Task.CompletedTask;
        }
    }

    private sealed class InMemoryVehicleRepositoryFake : IVehicleRepository
    {
        private readonly Dictionary<Guid, Vehicle> db = new();

        public Task Add(Vehicle vehicle)
        {
            this.db[vehicle.Id.Value] = vehicle;
            return Task.CompletedTask;
        }

        public Task Update(Vehicle vehicle)
        {
            this.db.TryGetValue(vehicle.Id.Value, out _);
            this.db[vehicle.Id.Value] = vehicle;
            return Task.CompletedTask;
        }

        public Task<Vehicle> GetVehicle(VehicleId id)
        {
            this.db.TryGetValue(id.Value, out var v);
            return Task.FromResult(v);
        }

        public Task<IReadOnlyList<Vehicle>> GetAvailable()
        {
            var list = new List<Vehicle>();
            foreach (var v in this.db.Values)
            {
                if (v.IsAvailable)
                {
                    list.Add(v);
                }
            }

            return Task.FromResult((IReadOnlyList<Vehicle>)list);
        }
    }
}
