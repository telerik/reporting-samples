using ObjectDataSourceCancellation.ViewerService;
using Telerik.Reporting.Cache.File;
using Telerik.Reporting.Services;
using Telerik.Reporting.Services.WebApi;

namespace ObjectDataSourceCancellation.FrameworkService;

public sealed class ReportsController : ReportsControllerBase
{
    static readonly IReportServiceConfiguration Configuration = new ReportServiceConfiguration
    {
        HostAppId = "ObjectDataSourceCancellationFramework",
        Storage = new FileStorage(),
        ReportSourceResolver = new CarsReportResolver(
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports"))
    };

    public ReportsController()
    {
        this.ReportServiceConfiguration = Configuration;
    }
}
