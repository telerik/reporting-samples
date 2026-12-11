using Telerik.Reporting;
using Telerik.Reporting.Services;

namespace ObjectDataSourceCancellation.ViewerService;

public sealed class CarsReportResolver : IReportSourceResolver
{
    readonly string reportPath;

    public CarsReportResolver(string reportsDirectory)
    {
        this.reportPath = Path.Combine(reportsDirectory, "Cars.trdp");
    }

    public ReportSource Resolve(
        string report,
        OperationOrigin operationOrigin,
        IDictionary<string, object> currentParameterValues)
    {
        if (!string.Equals(report, "Cars.trdp", StringComparison.Ordinal))
        {
            throw new ArgumentException("The sample supports only Cars.trdp.", nameof(report));
        }

        return new UriReportSource { Uri = this.reportPath };
    }
}
