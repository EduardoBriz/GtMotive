using System;
using System.Linq;
using System.Threading.Tasks;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles
{
    public sealed class ListAvailableVehiclesUseCase
    {
        private readonly Domain.Interfaces.IVehicleRepository vehicles;

        public ListAvailableVehiclesUseCase(Domain.Interfaces.IVehicleRepository vehicles)
        {
            this.vehicles = vehicles ?? throw new ArgumentNullException(nameof(vehicles));
        }

        public async Task Execute(IListAvailableVehiclesOutputPort output)
        {
            if (output is null)
            {
                throw new ArgumentNullException(nameof(output));
            }

            try
            {
                var list = await this.vehicles.GetAvailable().ConfigureAwait(false);

                var result = list.Select(v =>
                    new ListAvailableVehiclesOutput.VehicleModel(
                        v.Id.Value,
                        v.Plate.Value,
                        v.ManufactureDate.Value,
                        v.Type.ToString()));

                await output.StandardHandle(result).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                await output.BadRequest(ex.Message).ConfigureAwait(false);
            }
        }
    }
}
