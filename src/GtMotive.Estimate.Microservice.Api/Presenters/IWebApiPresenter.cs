using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Presenters;
public interface IWebApiPresenter
{
    IActionResult ActionResult { get; }
}