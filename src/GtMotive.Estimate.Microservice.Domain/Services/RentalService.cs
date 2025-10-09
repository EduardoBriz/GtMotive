using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.AggregateModels.Rentals.ValueObjects;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.Domain.Services;

public class RentalService
{
    private readonly IRentalRepository rentals;

    public RentalService(IRentalRepository rentals) => this.rentals = rentals;

    public async Task EnsurePersonCanRent(PersonId person)
    {
        var active = await this.rentals.GetActiveByPerson(person).ConfigureAwait(false);
        if (active is not null)
        {
            throw new InvalidOperationException("Person already has an active rental.");
        }
    }
}
