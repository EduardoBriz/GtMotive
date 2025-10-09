using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.Domain.AggregateModels.Vehicles.ValueObjects;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Presenters;

public sealed class VehicleCreatedPresenter : IWebApiPresenter
{
    public IActionResult ActionResult { get; private set; } = new StatusCodeResult(500);

    public Task StandardHandle(Guid id)
    {
        this.ActionResult = new OkObjectResult(id);
        return Task.CompletedTask;
    }

    public Task BadRequest(string message)
    {
        this.ActionResult = new BadRequestObjectResult(new { error = message });
        return Task.CompletedTask;
    }
}