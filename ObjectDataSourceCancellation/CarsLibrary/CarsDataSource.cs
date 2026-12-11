using System.Diagnostics;
using Telerik.Reporting;

namespace ObjectDataSourceCancellation.CarsLibrary;

public sealed class CarsDataSource : ICancellableDataSource
{
    readonly Guid instanceId = Guid.NewGuid();

    public CancellationToken CancellationToken { get; set; }

    public List<Car> GetCars(string runId)
    {
        if (!Guid.TryParse(runId, out var correlationId))
        {
            throw new ArgumentException("Supply a GUID to identify the retrieval run.", nameof(runId));
        }

        Trace.TraceInformation("Cars retrieval {0}: started (instance {1}).", correlationId, this.instanceId);

        try
        {
            this.CancellationToken.ThrowIfCancellationRequested();

            // This wait simulates I/O and wakes when the report token is canceled.
            this.CancellationToken.WaitHandle.WaitOne(TimeSpan.FromSeconds(30));
            this.CancellationToken.ThrowIfCancellationRequested();

            var cars = new List<Car>
            {
                new("Honda", "NSX GT", 2003),
                new("Nissan", "Skyline R34 GT-R", 2005),
                new("BMW", "M3", 2007),
                new("Mazda", "MX-5 SE", 2004),
                new("Audi", "S4", 2006),
                new("Renault", "R5 Turbo", 2006),
                new("Lotus", "Exige", 2007)
            };

            Trace.TraceInformation("Cars retrieval {0}: completed ({1} rows).", correlationId, cars.Count);
            return cars;
        }
        catch (OperationCanceledException) when (this.CancellationToken.IsCancellationRequested)
        {
            Trace.TraceInformation("Cars retrieval {0}: canceled.", correlationId);
            throw;
        }
    }
}
