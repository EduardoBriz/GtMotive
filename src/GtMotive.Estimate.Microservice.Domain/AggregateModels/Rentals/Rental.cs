using System;
using GtMotive.Estimate.Microservice.Domain.AggregateModels.Rentals.ValueObjects;
using GtMotive.Estimate.Microservice.Domain.AggregateModels.Vehicles.ValueObjects;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.Domain.Entities;

public class Rental : IAggregateRoot
{
    protected Rental()
    {
    }

    private Rental(RentalId id, VehicleId vehicleId, PersonId personId, DateTime startUtc)
    {
        this.Id = id;
        this.VehicleId = vehicleId;
        this.PersonId = personId;
        this.StartUtc = startUtc;
    }

    public bool IsActive => this.EndUtc == null;

    public RentalId Id { get; protected set; }

    public VehicleId VehicleId { get; protected set; }

    public PersonId PersonId { get; protected set; }

    public DateTime StartUtc { get; protected set; }

    public DateTime? EndUtc { get; protected set; }

    public static Rental Start(VehicleId vehicleId, PersonId personId)
        => new(new RentalId(Guid.NewGuid()), vehicleId, personId, DateTime.UtcNow);

    public void Close()
    {
        if (!this.IsActive)
        {
            throw new InvalidOperationException("Rental already closed.");
        }

        this.EndUtc = DateTime.UtcNow;
    }
}
