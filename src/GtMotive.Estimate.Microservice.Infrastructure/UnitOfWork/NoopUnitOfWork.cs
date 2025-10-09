using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.Infrastructure.UnitOfWork;

public class NoopUnitOfWork : IUnitOfWork
{
    public Task Save() => Task.CompletedTask;
}
