using SeaTelemetry;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;

namespace TestConsole
{
    public class TestMetrics : CMetricsBase
    {
        public const string MetricName = "TestApp";
        readonly Counter<int> _testCounter;
        readonly Gauge<int> _testGauge;
        readonly Histogram<int> _testHistogram;
        readonly ObservableCounter<long> _testObservableCounter;
        readonly ObservableGauge<long> _testObservableGauge;

        long _counter;
        long _count;

        public TestMetrics(string? version = null) 
            : base(MetricName, version)
        {
            _testCounter = base.GetCounter<int>("TestCounter");
            _testGauge = base.GetGauge<int>("TestGauge");
            _testObservableCounter = base.GetObservableCounter<long>("TestObservableCounter", () => Interlocked.Read(ref _counter));
            _testObservableGauge = base.GetObservableGauge<long>("TestObservableGauge", () => Interlocked.Read(ref _count));
            _testHistogram = base.GetHistogram<int>("TestHistogram");
        }

        public void IncrementCounter(int value = 1) => _testCounter.Add(value);
        public void RecordGauge(int value) => _testGauge.Record(value);
        public void IncrementHistogram(int value = 1) => _testHistogram.Record(value);

        public void IncrementObservableCounter() => Interlocked.Increment(ref _counter);
        public void RecordObservableGauge(int value) => Interlocked.Exchange(ref _count, value);

    }
}
