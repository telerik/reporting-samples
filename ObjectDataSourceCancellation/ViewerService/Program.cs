using System.Diagnostics;
using ObjectDataSourceCancellation.ViewerService;
using Telerik.Reporting.Cache.File;
using Telerik.Reporting.Services;

Trace.Listeners.Add(new ConsoleTraceListener());
Trace.AutoFlush = true;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSingleton<IReportServiceConfiguration>(sp => new ReportServiceConfiguration
{
    HostAppId = "ObjectDataSourceCancellation",
    ReportingEngineConfiguration = sp.GetRequiredService<IConfiguration>(),
    Storage = new FileStorage(),
    ReportSourceResolver = new CarsReportResolver(
        Path.Combine(builder.Environment.ContentRootPath, "Reports"))
});

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.Run();
