using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases.Rentals;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Controllers;

[ApiController]
[Route("rental")]
public class RentalController : ControllerBase
{
    private readonly IMediator mediator;

    public RentalController(IMediator mediator) => this.mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> Rent([FromBody] RentVehicleRequest request)
        => (await this.mediator.Send(request).ConfigureAwait(false)).ActionResult;

    [HttpPost("{rentalId:guid}/return")]
    public async Task<IActionResult> Return([FromRoute] Guid rentalId)
        => (await this.mediator.Send(new ReturnVehicleRequest { RentalId = rentalId }).ConfigureAwait(false)).ActionResult;
}