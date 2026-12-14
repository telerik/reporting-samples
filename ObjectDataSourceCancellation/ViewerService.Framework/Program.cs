using System.Diagnostics;
using System.Text;
using System.Web.Http;
using Microsoft.Owin.Hosting;
using Owin;
using Telerik.Reporting.Services.WebApi;

namespace ObjectDataSourceCancellation.FrameworkService;

public static class Program
{
    public static void Main()
    {
        Trace.Listeners.Add(new ConsoleTraceListener());
        Trace.AutoFlush = true;

        const string address = "http://localhost:5268/";
        using (WebApp.Start(address, Configure))
        {
            Console.WriteLine("Viewer: " + address);
            Console.WriteLine("Press Enter to stop the service.");
            Console.ReadLine();
        }
    }

    static void Configure(IAppBuilder app)
    {
        var config = new HttpConfiguration();
        ReportsControllerConfiguration.RegisterRoutes(config);
        app.MapWhen(context => context.Request.Path.Value == "/", branch =>
        {
            branch.Run(async context =>
            {
                var viewerPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wwwroot", "index.html");
                context.Response.ContentType = "text/html; charset=utf-8";
                await context.Response.WriteAsync(File.ReadAllText(viewerPath, Encoding.UTF8));
            });
        });
        app.UseWebApi(config);
    }
}
