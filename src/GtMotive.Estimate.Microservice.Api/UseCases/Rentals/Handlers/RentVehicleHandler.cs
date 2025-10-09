using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.Presenters;
using GtMotive.Estimate.Microservice.Api.UseCases.Rentals;
using GtMotive.Estimate.Microservice.ApplicationCore.DTOs;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Rentals;
using GtMotive.Estimate.Microservice.Domain.AggregateModels.Rentals.ValueObjects;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Rentals;

public sealed class RentVehicleHandler : IRequestHandler<RentVehicleRequest, IWebApiPresenter>, IRentVehicleOutputPort
{
    private readonly RentVehicleUseCase useCase;
    private readonly RentPresenter presenter;

    public RentVehicleHandler(RentVehicleUseCase useCase, RentPresenter presenter)
    {
        this.useCase = useCase;
        this.presenter = presenter;
    }

    public async Task<IWebApiPresenter> Handle(RentVehicleRequest request, CancellationToken cancellationToken)
    {
        if (request == null)
        {
            await this.presenter.BadRequest("Request is null").ConfigureAwait(false);
            return this.presenter;
        }

        await this.useCase.Execute(new RentVehicleInput(request.VehicleId, request.PersonId), this).ConfigureAwait(false);
        return this.presenter;
    }

    public Task StandardHandle(RentalId rentalId) => this.presenter.Created(rentalId.Value);

    public Task BadRequest(string message) => this.presenter.BadRequest(message);

    public Task NotFound(string message) => this.presenter.NotFound(message);
}