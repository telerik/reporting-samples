using Microsoft.AspNetCore.Mvc;
using Telerik.Reporting.Services;
using Telerik.Reporting.Services.AspNetCore;

namespace OrderedBlocks;

[Route("api/reports")]
[ApiController]
public sealed class ReportsController(IReportServiceConfiguration configuration)
    : ReportsControllerBase(configuration);
