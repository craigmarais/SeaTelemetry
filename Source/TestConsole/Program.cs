using OpenTelemetry;
using OpenTelemetry.Metrics;
using SeaTelemetry;
using TestConsole;

Console.WriteLine("Hello, World!");

CancellationTokenSource cts = new();

using var meterProvider = Sdk.CreateMeterProviderBuilder()
    .AddMeter(TestMetrics.MetricName)
    //.AddConsoleExporter()
    .AddReader(new PeriodicExportingMetricReader(new CConsoleExporter(), 5000))
    .Build();

TestMetrics metrics = new TestMetrics();

Console.CancelKeyPress += (e, v) =>
{
    if (v.Cancel)
        cts.Cancel();
};

while (!cts.IsCancellationRequested)
{
    Console.ReadLine();
    metrics.IncrementCounter();
    metrics.RecordGauge(20);
    metrics.IncrementHistogram();
    metrics.IncrementObservableCounter();
    metrics.RecordObservableGauge(120);
}