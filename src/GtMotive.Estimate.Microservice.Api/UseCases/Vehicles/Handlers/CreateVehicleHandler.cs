using System;
using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.Presenters;
using GtMotive.Estimate.Microservice.Api.UseCases.Vehicles.Requests;
using GtMotive.Estimate.Microservice.ApplicationCore.DTOs;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Vehicles;

public sealed class CreateVehicleHandler : IRequestHandler<CreateVehicleRequest, IWebApiPresenter>, ICreateVehicleOutputPort
{
    private readonly CreateVehicleUseCase useCase;
    private readonly VehicleCreatedPresenter presenter;

    public CreateVehicleHandler(CreateVehicleUseCase useCase, VehicleCreatedPresenter presenter)
    {
        this.useCase = useCase;
        this.presenter = presenter;
    }

    public async Task<IWebApiPresenter> Handle(CreateVehicleRequest request, CancellationToken cancellationToken)
    {
        if (request == null)
        {
            await this.presenter.BadRequest("Request is null").ConfigureAwait(false);
            return this.presenter;
        }

        var input = new CreateVehicleInput(request.Plate, request.ManufactureDate, request.Type);
        await this.useCase.Execute(input, this).ConfigureAwait(false);
        return this.presenter;
    }

    public Task StandardHandle(Guid id) => this.presenter.StandardHandle(id);

    public Task BadRequest(string message) => this.presenter.BadRequest(message);
}