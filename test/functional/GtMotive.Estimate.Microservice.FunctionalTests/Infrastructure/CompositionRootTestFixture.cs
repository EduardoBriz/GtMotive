using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api;
using GtMotive.Estimate.Microservice.ApplicationCore;
using GtMotive.Estimate.Microservice.Infrastructure;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

[assembly: CLSCompliant(false)]

namespace GtMotive.Estimate.Microservice.FunctionalTests.Infrastructure
{
    public sealed class CompositionRootTestFixture : IDisposable, IAsyncLifetime
    {
        private readonly ServiceProvider serviceProvider;

        public CompositionRootTestFixture()
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();

            var services = new ServiceCollection();
            this.Configuration = configuration;
            ConfigureServices(services);
            services.AddSingleton<IConfiguration>(configuration);
            this.serviceProvider = services.BuildServiceProvider();
        }

        public IConfiguration Configuration { get; }

        public Task InitializeAsync() => Task.CompletedTask;

        public Task DisposeAsync() => Task.CompletedTask;

        public Task UsingHandlerForRequest<TRequest>(Func<IRequestHandler<TRequest, Unit>, Task> handlerAction)
            where TRequest : IRequest<Unit>
        {
            if (handlerAction is null)
            {
                throw new ArgumentNullException(nameof(handlerAction));
            }

            return this.UsingHandlerForRequestCore(handlerAction);
        }

        private async Task UsingHandlerForRequestCore<TRequest>(Func<IRequestHandler<TRequest, Unit>, Task> handlerAction)
            where TRequest : IRequest<Unit>
        {
            using var scope = this.serviceProvider.CreateScope();
            var handler = scope.ServiceProvider.GetRequiredService<IRequestHandler<TRequest, Unit>>();

            Debug.Assert(handler != null, $"Handler for {typeof(TRequest).Name} not registered");

            await handlerAction(handler).ConfigureAwait(false);
        }

        public Task UsingHandlerForRequestResponse<TRequest, TResponse>(Func<IRequestHandler<TRequest, TResponse>, Task> handlerAction)
            where TRequest : IRequest<TResponse>
        {
            if (handlerAction is null)
            {
                throw new ArgumentNullException(nameof(handlerAction));
            }

            return this.UsingHandlerForRequestResponseCore(handlerAction);
        }

        private async Task UsingHandlerForRequestResponseCore<TRequest, TResponse>(
            Func<IRequestHandler<TRequest, TResponse>, Task> handlerAction)
            where TRequest : IRequest<TResponse>
        {
            using var scope = this.serviceProvider.CreateScope();
            var handler = scope.ServiceProvider.GetRequiredService<IRequestHandler<TRequest, TResponse>>();

            Debug.Assert(handler != null, $"Handler for {typeof(TRequest).Name} not registered");

            await handlerAction(handler).ConfigureAwait(false);
        }

        public Task UsingRepository<TRepository>(Func<TRepository, Task> handlerAction)
        {
            if (handlerAction is null)
            {
                throw new ArgumentNullException(nameof(handlerAction));
            }

            return this.UsingRepositoryCore(handlerAction);
        }

        private async Task UsingRepositoryCore<TRepository>(Func<TRepository, Task> handlerAction)
        {
            using var scope = this.serviceProvider.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<TRepository>();

            Debug.Assert(repo != null, $"Repository {typeof(TRepository).Name} not registered");

            await handlerAction(repo).ConfigureAwait(false);
        }

        public void Dispose()
        {
            this.serviceProvider.Dispose();
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            services.AddApiDependencies();
            services.AddLogging();
            services.AddBaseInfrastructure(true);

            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(ApiMarker).Assembly);
                cfg.RegisterServicesFromAssembly(typeof(ApplicationCoreMarker).Assembly);
                cfg.RegisterServicesFromAssembly(typeof(InfrastructureAssemblyMarker).Assembly); // capa Infraestructura
            });
        }
    }
}
