using System.Collections.Concurrent;
using System.Diagnostics.Metrics;

namespace SeaTelemetry
{
    public class CMetricsBase : IDisposable
    {
        readonly bool _ownsMeter;
        readonly ConcurrentDictionary<string, Instrument> _instruments = [];

        protected Meter Meter { get; }

        protected CMetricsBase(IMeterFactory meterFactory, string meterName, string? version = null)
        {
            Meter = meterFactory.Create(meterName, version);
            _ownsMeter = false;
        }

        protected CMetricsBase(string meterName, string? version = null)
        {
            Meter = new Meter(meterName, version);
            _ownsMeter = true;
        }

        protected Counter<T> GetCounter<T>(string name, string? unit = null) where T : struct
        {
            return GetOrCreateInstrument(name, () => Meter.CreateCounter<T>(name, unit));
        }

        protected ObservableCounter<T> GetObservableCounter<T>(string name, Func<T> observeValue, string? unit = null) where T : struct
        {
            return GetOrCreateInstrument(name, () => Meter.CreateObservableCounter<T>(name, observeValue, unit));
        }

        protected Gauge<T> GetGauge<T>(string name, string? unit = null) where T : struct
        {
            return GetOrCreateInstrument(name, () => Meter.CreateGauge<T>(name, unit));
        }

        protected ObservableGauge<T> GetObservableGauge<T>(string name, Func<T> observeValue, string? unit = null) where T : struct
        {
            return GetOrCreateInstrument(name, () => Meter.CreateObservableGauge<T>(name, observeValue, unit));
        }

        protected Histogram<T> GetHistogram<T>(string name, string? unit = null) where T : struct
        {
            return GetOrCreateInstrument(name, () => Meter.CreateHistogram<T>(name, unit));
        }

        TInstrument GetOrCreateInstrument<TInstrument>(string name, Func<TInstrument> ctor)
            where TInstrument : Instrument
        {
            var instrument = _instruments.GetOrAdd(name, ctor());

            if (instrument is TInstrument typedInstrument)
                return typedInstrument;

            throw new InvalidOperationException(
                $"Metric name collision on meter '{Meter.Name}': '{name} was [already registered as '${instrument.GetType().Name}' and cannot be re-registered as '{typeof(TInstrument).Name}'.");
        }

        public void Dispose()
        {
            if (_ownsMeter)
                Meter.Dispose();

            GC.SuppressFinalize(this);
        }
    }
}
