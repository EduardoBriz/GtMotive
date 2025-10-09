using System;
using GtMotive.Estimate.Microservice.Api.Presenters;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Rentals;
public sealed class ReturnVehicleRequest : IRequest<IWebApiPresenter>
{
    public Guid RentalId { get; set; }
}