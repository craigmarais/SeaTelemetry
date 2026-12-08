using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OpenTelemetry.Metrics;

namespace SeaTelemetry
{
    public static class CTelemetryServiceCollectionExtensions
    {
        public static IServiceCollection InstallCTelemetry<TMetrics>(this IServiceCollection services, string meterName) 
            where TMetrics : CMetricsBase
        {
            services.AddMetrics();
            services.TryAddSingleton<TMetrics>();

            services.ConfigureOpenTelemetryMeterProvider(metrics =>
            {
                metrics.AddMeter(meterName);
            });

            return services;
        }
    }
}
