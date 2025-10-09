using System;
using GtMotive.Estimate.Microservice.Domain.AggregateModels.Vehicles.ValueObjects;
using GtMotive.Estimate.Microservice.Domain.Enums;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.Domain.Entities;

// AR base (abstract)
public abstract class Vehicle : IAggregateRoot
{
    protected Vehicle()
    {
    }

    protected Vehicle(VehicleId id, Plate plate, ManufactureDate manufactureDate, VehicleType type)
    {
        if (manufactureDate.OlderThanYears(5))
        {
            throw new InvalidOperationException("Vehicle cannot be older than 5 years.");
        }

        this.Id = id;
        this.Plate = plate;
        this.ManufactureDate = manufactureDate;
        this.Type = type;
        this.IsAvailable = true;
    }

    public VehicleId Id { get; protected set; }

    public Plate Plate { get; protected set; }

    public ManufactureDate ManufactureDate { get; protected set; }

    public bool IsAvailable { get; protected set; }

    public VehicleType Type { get; protected set; }

    public virtual void Rent()
    {
        if (!this.IsAvailable)
        {
            throw new InvalidOperationException("Vehicle is already rented.");
        }

        this.IsAvailable = false;
    }

    public virtual void Returned()
    {
        if (this.IsAvailable)
        {
            throw new InvalidOperationException("Vehicle is not currently rented.");
        }

        this.IsAvailable = true;
    }
}
