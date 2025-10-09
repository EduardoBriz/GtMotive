using System;
using System.ComponentModel.DataAnnotations;
using GtMotive.Estimate.Microservice.Api.Presenters;
using GtMotive.Estimate.Microservice.Domain.Enums;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.Requests;

public sealed class CreateVehicleRequest : IRequest<IWebApiPresenter>
{
    [Required]
    public string Plate { get; set; } = default!;

    [Required]
    public DateTime ManufactureDate { get; set; }

    [Required]
    public VehicleType Type { get; set; }
}
