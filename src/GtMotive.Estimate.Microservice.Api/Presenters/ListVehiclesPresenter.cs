using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using static GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.ListAvailableVehiclesOutput;

namespace GtMotive.Estimate.Microservice.Api.Presenters;

public sealed class ListVehiclesPresenter : IWebApiPresenter
{
    public IActionResult ActionResult { get; private set; } = new StatusCodeResult(500);

    public Task Ok(IEnumerable<VehicleModel> vehicles)
    {
        this.ActionResult = new OkObjectResult(vehicles);
        return Task.CompletedTask;
    }

    public Task BadRequest(string message)
    {
        this.ActionResult = new BadRequestObjectResult(new { error = message });
        return Task.CompletedTask;
    }
}