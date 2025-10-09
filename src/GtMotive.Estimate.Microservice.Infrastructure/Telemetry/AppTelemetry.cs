using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using Microsoft.ApplicationInsights;

namespace GtMotive.Estimate.Microservice.Infrastructure.Telemetry
{
    [ExcludeFromCodeCoverage]
    public class AppTelemetry : ITelemetry
    {
        private readonly TelemetryClient telemetryClient;

        public AppTelemetry(TelemetryClient telemetry)
        {
            this.telemetryClient = telemetry;
        }

        public void TrackEvent(string eventName, IDictionary<string, string> properties = null, IDictionary<string, double> metrics = null)
        {
            this.telemetryClient.TrackEvent(eventName, properties, metrics);
        }

        public void TrackMetric(string name, double value, IDictionary<string, string> properties = null)
        {
            this.telemetryClient.TrackMetric(name, value, properties);
        }
    }
}
