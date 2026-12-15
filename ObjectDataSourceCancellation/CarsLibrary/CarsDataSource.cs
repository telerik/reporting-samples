using System.Diagnostics;
using Telerik.Reporting;

namespace ObjectDataSourceCancellation.CarsLibrary;

public sealed class CarsDataSource : ICancellableDataSource
{
    readonly Guid instanceId = Guid.NewGuid();

    public CancellationToken CancellationToken { get; set; }

    public IEnumerable<Car> GetCars(string runId)
    {
        if (!Guid.TryParse(runId, out var correlationId))
        {
            throw new ArgumentException("Supply a GUID to identify the retrieval run.", nameof(runId));
        }

        Trace.TraceInformation("Cars retrieval {0}: started (instance {1}).", correlationId, this.instanceId);

        var cars = new[]
        {
            new Car("Honda", "NSX GT", 2003),
            new Car("Nissan", "Skyline R34 GT-R", 2005),
            new Car("BMW", "M3", 2007),
            new Car("Mazda", "MX-5 SE", 2004),
            new Car("Audi", "S4", 2006),
            new Car("Renault", "R5 Turbo", 2006),
            new Car("Lotus", "Exige", 2007)
        };
        var total = Stopwatch.StartNew();
        var loaded = 0;
        foreach (var car in cars)
        {
            var item = Stopwatch.StartNew();
            try
            {
                this.CancellationToken.ThrowIfCancellationRequested();
                this.CancellationToken.WaitHandle.WaitOne(TimeSpan.FromSeconds(3));
                this.CancellationToken.ThrowIfCancellationRequested();
            }
            catch (OperationCanceledException) when (this.CancellationToken.IsCancellationRequested)
            {
                Trace.TraceInformation("Cars retrieval {0}: canceled. Loaded {1} of {2} cars in {3:F1} s.",
                    correlationId, loaded, cars.Length, total.Elapsed.TotalSeconds);
                throw;
            }

            loaded++;
            Trace.TraceInformation("Cars retrieval {0}: loaded {1} {2} ({3}/{4}); car: {5:F1} s, total: {6:F1} s.",
                correlationId, car.Manufacturer, car.Model, loaded, cars.Length,
                item.Elapsed.TotalSeconds, total.Elapsed.TotalSeconds);
            yield return car;
        }

        Trace.TraceInformation("Cars retrieval {0}: completed ({1} rows). Total: {2:F1} s.",
            correlationId, loaded, total.Elapsed.TotalSeconds);
    }
}
