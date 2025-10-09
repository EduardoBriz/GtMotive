using System.Threading;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.Presenters;
using GtMotive.Estimate.Microservice.Api.UseCases.Rentals;
using GtMotive.Estimate.Microservice.ApplicationCore.DTOs;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Rentals;
using MediatR;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Rentals;

public sealed class ReturnVehicleHandler : IRequestHandler<ReturnVehicleRequest, IWebApiPresenter>, IReturnVehicleOutputPort
{
    private readonly ReturnVehicleUseCase useCase;
    private readonly ReturnPresenter presenter;

    public ReturnVehicleHandler(ReturnVehicleUseCase useCase, ReturnPresenter presenter)
    {
        this.useCase = useCase;
        this.presenter = presenter;
    }

    public async Task<IWebApiPresenter> Handle(ReturnVehicleRequest request, CancellationToken cancellationToken)
    {
        if (request == null)
        {
            await this.presenter.BadRequest("Request is null").ConfigureAwait(false);
            return this.presenter;
        }

        await this.useCase.Execute(new ReturnVehicleInput(request.RentalId), this).ConfigureAwait(false);
        return this.presenter;
    }

    public Task StandardHandle() => this.presenter.Ok();

    public Task NotFound(string message) => this.presenter.NotFound(message);

    public Task BadRequest(string message) => this.presenter.BadRequest(message);
}