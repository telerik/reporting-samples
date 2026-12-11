using Microsoft.AspNetCore.Mvc;
using Telerik.Reporting.Services;
using Telerik.Reporting.Services.AspNetCore;

namespace ObjectDataSourceCancellation.ViewerService.Controllers;

[ApiController]
[Route("api/reports")]
public sealed class ReportsController : ReportsControllerBase
{
    public ReportsController(IReportServiceConfiguration configuration)
        : base(configuration)
    {
    }
}
