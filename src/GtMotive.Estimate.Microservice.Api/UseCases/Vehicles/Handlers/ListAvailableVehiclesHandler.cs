using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.Presenters;
using GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.Requests;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Vehicles;

public sealed class ListAvailableVehiclesHandler : IRequestHandler<ListAvailableVehiclesRequest, IWebApiPresenter>, IListAvailableVehiclesOutputPort
{
    private readonly ListAvailableVehiclesUseCase useCase;
    private readonly ListVehiclesPresenter presenter;

    public ListAvailableVehiclesHandler(ListAvailableVehiclesUseCase useCase, ListVehiclesPresenter presenter)
    {
        this.useCase = useCase;
        this.presenter = presenter;
    }

    public async Task<IWebApiPresenter> Handle(ListAvailableVehiclesRequest request, CancellationToken cancellationToken)
    {
        await this.useCase.Execute(this).ConfigureAwait(false);
        return this.presenter;
    }

    public Task StandardHandle(IEnumerable<ListAvailableVehiclesOutput.VehicleModel> vehicles) => this.presenter.Ok(vehicles);

    public Task BadRequest(string message) => this.presenter.BadRequest(message);
}