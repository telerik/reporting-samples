using Telerik.Reporting;
using Telerik.Reporting.Services;

namespace OrderedBlocks;

public sealed class BlocksReportSourceResolver : IReportSourceResolver
{
    public ReportSource Resolve(string reportId, OperationOrigin operationOrigin,
        IDictionary<string, object> currentParameterValues)
    {
        if (reportId != BlocksReport.ReportId)
            throw new ArgumentException($"Unknown report: {reportId}", nameof(reportId));

        // The service can resolve the report several times, so return a fresh instance each time.
        return new InstanceReportSource { ReportDocument = new BlocksReport() };
    }
}
