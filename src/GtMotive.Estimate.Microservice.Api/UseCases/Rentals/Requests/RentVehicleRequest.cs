using System;
using GtMotive.Estimate.Microservice.Api.Presenters;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Rentals;
public sealed class RentVehicleRequest : IRequest<IWebApiPresenter>
{
    public Guid VehicleId { get; set; }

    public Guid PersonId { get; set; }
}