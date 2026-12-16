using Telerik.Reporting.Services.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
var reportsPath = Path.Combine(builder.Environment.ContentRootPath, "Reports");

builder.Services.AddMvc().AddTelerikReporting("OrderedBlocksTrdxSample", reportsPath);

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();
app.UseTelerikReporting();
app.Run();
