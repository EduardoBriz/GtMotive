using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.Requests;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Controllers;

[ApiController]
[Route("vehicle")]
public class VehicleController : ControllerBase
{
    private readonly IMediator mediator;

    public VehicleController(IMediator mediator) => this.mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVehicleRequest request)
        => (await this.mediator.Send(request).ConfigureAwait(false)).ActionResult;

    [HttpGet]
    public async Task<IActionResult> ListAvailable()
        => (await this.mediator.Send(new ListAvailableVehiclesRequest()).ConfigureAwait(false)).ActionResult;
}