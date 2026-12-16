using OrderedBlocks;
using Telerik.Reporting.Cache.File;
using Telerik.Reporting.Services;
using Telerik.Reporting.Services.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMvc().AddTelerikReporting(new ReportServiceConfiguration
{
    HostAppId = "OrderedBlocksSample",
    Storage = new FileStorage(),
    ReportSourceResolver = new BlocksReportSourceResolver()
});

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();
app.UseTelerikReporting();
app.Run();
