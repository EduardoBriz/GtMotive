using System;
using FluentAssertions;
using GtMotive.Estimate.Microservice.Domain.AggregateModels.Vehicles.ValueObjects;
using GtMotive.Estimate.Microservice.Domain.Entities;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests;

public sealed class VehicleRentTests
{
    [Fact]
    public void RentShouldMarkVehicleAsNotAvailable()
    {
        var v = new Car(new VehicleId(Guid.NewGuid()), new Plate("TEST-123"), new ManufactureDate(new DateTime(2023, 1, 1)));

        v.Rent();

        v.IsAvailable.Should().BeFalse();
    }

    [Fact]
    public void RentShouldThrowWhenAlreadyRented()
    {
        var v = new Car(new VehicleId(Guid.NewGuid()), new Plate("TEST-123"), new ManufactureDate(new DateTime(2023, 1, 1)));
        v.Rent();

        Action act = () => v.Rent();

        act.Should().Throw<InvalidOperationException>();
    }
}
