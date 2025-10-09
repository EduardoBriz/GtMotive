using GtMotive.Estimate.Microservice.Api.Presenters;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.Requests;
public sealed class ListAvailableVehiclesRequest : IRequest<IWebApiPresenter>
{
}