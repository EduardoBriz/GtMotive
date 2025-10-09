using System;
using System.Diagnostics.CodeAnalysis;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection;
using GtMotive.Estimate.Microservice.Api;
using GtMotive.Estimate.Microservice.ApplicationCore;
using GtMotive.Estimate.Microservice.Host.Configuration;
using GtMotive.Estimate.Microservice.Host.DependencyInjection;
using GtMotive.Estimate.Microservice.Infrastructure;
using GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Settings;
using IdentityServer4.AccessTokenValidation;
using MediatR;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace GtMotive.Estimate.Microservice.Host
{

    [SuppressMessage("Design", "CA1052", Justification = "Instantiated via private static field so WebApplicationFactory<Program> can discover the entry type.")]
    public class Program
    {
        public static void Main(string[] args)
        {
            _ = Instance;

            var builder = WebApplication.CreateBuilder(args);

            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console(outputTemplate:
                    "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}{NewLine}")
                .CreateBootstrapLogger();

            builder.Services.AddApiLayer();
            builder.Services.AddApplicationCore();
            builder.Services.AddInfrastructure(builder.Configuration);
            builder.Services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(ApiMarker).Assembly);
                cfg.RegisterServicesFromAssembly(typeof(ApplicationCoreMarker).Assembly);
            });

            builder.Services.AddTransient<Api.Presenters.VehicleCreatedPresenter>();
            builder.Services.AddTransient<Api.Presenters.ListVehiclesPresenter>();
            builder.Services.AddTransient<Api.Presenters.RentPresenter>();
            builder.Services.AddTransient<Api.Presenters.ReturnPresenter>();

            builder.Services.AddControllers(ApiConfiguration.ConfigureControllers)
                .WithApiControllers();

            builder.Services.AddBaseInfrastructure(builder.Environment.IsDevelopment());

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
                options.KnownNetworks.Clear();
                options.KnownProxies.Clear();
            });

            var appSettingsSection = builder.Configuration.GetSection("AppSettings");
            builder.Services.Configure<AppSettings>(appSettingsSection);
            builder.Services.Configure<MongoDbSettings>(builder.Configuration.GetSection("MongoDb"));

            builder.Services.AddApplicationInsightsTelemetry();

            builder.Host.UseSerilog((ctx, services, logger) =>
            {
                var telemetryConfiguration = services.GetRequiredService<TelemetryConfiguration>();

                logger
                    .ReadFrom.Configuration(ctx.Configuration)
                    .Enrich.FromLogContext()
                    .WriteTo.Console()
                    .WriteTo.ApplicationInsights(telemetryConfiguration, TelemetryConverter.Traces);
            });

            builder.Services.AddSwagger(
                appSettingsSection.Get<AppSettings>() ?? new AppSettings(),
                builder.Configuration);

            var app = builder.Build();

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Vehicle Rental API v1");
                c.RoutePrefix = "swagger";
            });

            var pathBase = new PathBase(builder.Configuration.GetValue("PathBase", defaultValue: PathBase.DefaultPathBase));
            if (!pathBase.IsDefault)
            {
                var pathBaseString = pathBase.CurrentWithoutTrailingSlash;

                if (!string.IsNullOrWhiteSpace(pathBaseString))
                {
                    if (!pathBaseString.StartsWith('/'))
                    {
                        pathBaseString = "/" + pathBaseString;
                    }

                    app.UsePathBase(pathBaseString);
                }
            }

            app.UseForwardedHeaders();

            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseSwaggerInApplication(pathBase, builder.Configuration);

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }

        private static readonly Program Instance = new();

        private Program()
        {
        }
    }
}
