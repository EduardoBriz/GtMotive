using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Presenters;

public sealed class RentPresenter : IWebApiPresenter
{
    public IActionResult ActionResult { get; private set; } = new StatusCodeResult(500);

    public Task Created(Guid id)
    {
        this.ActionResult = new CreatedResult($"/rentals/{id}", new { rentalId = id });
        return Task.CompletedTask;
    }

    public Task BadRequest(string message)
    {
        this.ActionResult = new BadRequestObjectResult(new { error = message });
        return Task.CompletedTask;
    }

    public Task NotFound(string message)
    {
        this.ActionResult = new NotFoundObjectResult(new { error = message });
        return Task.CompletedTask;
    }
}