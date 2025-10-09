using System.Threading.Tasks;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases;

public interface IReturnVehicleOutputPort
{
    Task StandardHandle();

    Task BadRequest(string message);

    Task NotFound(string message);
}
