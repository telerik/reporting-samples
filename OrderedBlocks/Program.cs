using OrderedBlocks;
using Telerik.Reporting.Cache.File;
using Telerik.Reporting.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSingleton<IReportServiceConfiguration>(new ReportServiceConfiguration
{
    HostAppId = "OrderedBlocksSample",
    Storage = new FileStorage(),
    ReportSourceResolver = new BlocksReportSourceResolver()
});

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.Run();
