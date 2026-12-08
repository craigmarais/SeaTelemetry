using OpenTelemetry;
using OpenTelemetry.Metrics;

namespace SeaTelemetry
{
    public class CConsoleExporter : BaseExporter<Metric>
    {
        public override ExportResult Export(in Batch<Metric> batch)
        {
            try
            {
                foreach (var metric in batch)
                {
                    foreach (ref readonly var metricPoint in metric.GetMetricPoints())
                    {
                        switch (metric.MetricType)
                        {
                            case MetricType.LongSum:
                            case MetricType.LongSumNonMonotonic:
                                Console.WriteLine($"{metric.Name} = {metricPoint.GetSumLong()}");
                                break;
                            case MetricType.DoubleSum:
                            case MetricType.DoubleSumNonMonotonic:
                                Console.WriteLine($"{metric.Name} = {metricPoint.GetSumDouble()}");
                                break;
                            case MetricType.LongGauge:
                                Console.WriteLine($"{metric.Name} = {metricPoint.GetGaugeLastValueLong()}");
                                break;
                            case MetricType.DoubleGauge:
                                Console.WriteLine($"{metric.Name} = {metricPoint.GetGaugeLastValueDouble()}");
                                break;
                            case MetricType.Histogram:
                            case MetricType.ExponentialHistogram:
                                Console.WriteLine($"{metric.Name} = {metricPoint.GetHistogramSum() / metricPoint.GetHistogramCount()}");
                                break;
                        }
                    }
                }
                return ExportResult.Success;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error in {nameof(CConsoleExporter)}: {e}");
                return ExportResult.Failure;
            }
        }
    }
}
