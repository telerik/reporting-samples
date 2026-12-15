# Canceling Cars Data Retrieval

This preview sample demonstrates cooperative cancellation in an ObjectDataSource business object. An ASP.NET Core or .NET Framework Reporting REST Service hosts the text-only `Cars.trdp` report in the HTML5 Report Viewer.

> **Package requirement:** This sample uses Telerik Reporting `20.3.26.1216` packages. Their public availability has not been established.

## Prerequisites

Prepare the following prerequisites:

- Windows and the .NET 10 SDK. This example was validated on Windows.
- The .NET Framework 4.8 developer pack to build and run the Framework host.
- A Telerik Reporting license. Configure licensing outside the repository.
- A NuGet feed containing `Telerik.Reporting`, `Telerik.Reporting.Services.AspNetCore`, and `Telerik.Reporting.Services.WebApi` version `20.3.26.1216`. On the development machine, the `TelerikLocalPackages` feed points to `C:\TelerikLocalPackages`. The packages are not included in this repository.
- Access to NuGet.org for the packages' other dependencies, or the required cached dependencies.
- Internet access for the viewer's jQuery and Kendo theme assets. The viewer script itself comes from the REST Service.

## Projects

The solution contains these projects:

- `CarsLibrary`: The seven Cars records and cancel-aware business object, built for .NET 10 and .NET Framework 4.8.
- `ViewerService`: The ASP.NET Core Reporting REST Service, `Reports\Cars.trdp`, a resolver restricted to that report, and an HTML5 viewer.
- `ViewerService.Framework`: The .NET Framework 4.8 Web API REST Service. It uses the same report, viewer, and business-object source.
- `Tests`: Focused executable checks for the packaged report, retrieval, and cancellation.

`Tests\Verify-RestCancellation.ps1` verifies cancellation through the actual REST endpoints and checks the rendered Cars content.

## Editing the Report

Open `ViewerService\Reports\Cars.trdp` in a compatible Standalone Report Designer for .NET to change its layout. The report uses an ObjectDataSource with the following settings:

| Setting | Value |
| --- | --- |
| Business-object type | `ObjectDataSourceCancellation.CarsLibrary.CarsDataSource` |
| Assembly | `CarsLibrary` |
| Data member | `GetCars` |
| Method parameter | `runId`, type `System.String`, value `=Parameters.RunId.Value` |

The hidden `RunId` report parameter defaults to the empty GUID. Keep it when you edit the report.

The TRDP contains the layout and data-source configuration, not the business-object assembly. The REST Service deploys `CarsLibrary.dll` through its project reference. For designer data preview or the ObjectDataSource wizard, register that assembly and its dependencies with a compatible designer as described in the [ObjectDataSource documentation](https://docs.telerik.com/reporting/designing-reports/connecting-to-data/data-source-components/objectdatasource-component/overview). Design-time retrieval does not demonstrate report cancellation.

## Building and Running

If the local package directory is not yet a registered NuGet source, register it once:

```powershell
dotnet nuget add source C:\TelerikLocalPackages --name TelerikLocalPackages
```

Use `dotnet nuget list source` to check existing sources and avoid registering the same name twice. On another machine, use the directory that contains the same packages.

From this sample directory, restore and build the solution:

```powershell
dotnet build .\ObjectDataSourceCancellation.sln
```

`Directory.Build.props` pins the Telerik Reporting package references to `20.3.26.1216` by default. No manually built product assemblies or assembly overrides are required.

The viewer script URL in `ViewerService\wwwroot\index.html` includes the same version. Update the URL whenever you change `TelerikReportingVersion`. If the browser displays a viewer and service version mismatch after an upgrade, reload the page with `Ctrl+F5` to discard cached assets.

Start the already-built service and capture its output:

```powershell
$serviceLog = Join-Path $env:TEMP 'cars-cancellation-service.log'
dotnet run --project .\ViewerService --no-build 2>&1 |
    Tee-Object -FilePath $serviceLog
```

Open `http://127.0.0.1:5267`. The service listens only on loopback by default and is a development example, not a production hosting configuration.

### Running the .NET Framework Host

After you build the solution, run the Framework host from the sample directory:

```powershell
$serviceLog = Join-Path $env:TEMP 'cars-cancellation-framework-service.log'
.\ViewerService.Framework\bin\Debug\net48\ViewerService.Framework.exe 2>&1 |
    Tee-Object -FilePath $serviceLog
```

Open `http://localhost:5268`. The console application uses OWIN self-hosting and binds to localhost. Press `Enter` in the console to stop it. If Windows denies access to the URL, configure the required HTTP URL reservation for the current user or run the host with appropriate permissions.

In Visual Studio, set `ViewerService.Framework` as the startup project to run the .NET Framework sample. Set `ViewerService` as the startup project to run the .NET 10 sample.

## Reproducing Cancellation

Use the following procedure to verify the behavior:

1. Open the viewer and watch the server output for `Cars retrieval <run-id>: loaded Honda NSX GT (1/7)` and the elapsed times.
2. Select **Stop** in the viewer toolbar before all seven cars load.
3. Confirm that the server reports `Cars retrieval <run-id>: canceled.` rather than `completed (7 rows).`.
4. Select **Refresh** and allow retrieval to finish. Confirm that the report displays Honda, Nissan, BMW, Mazda, Audi, Renault, and Lotus.

The `RunId` report parameter is a GUID for diagnostic correlation and distinct requests. It is not a cancellation token. The viewer creates a new value when the page loads. The standard **Refresh** command requests a fresh render.

The current engine checks cancellation state at approximately three-second intervals. The viewer can stop before the data source receives cancellation. A stopped spinner alone does not establish that the business object stopped.

## How Cancellation Works

The example follows this flow:

1. The viewer's **Stop** command sends a document-release DELETE request to the Reporting REST Service.
2. The service records the cancellation request for that document.
3. The engine's background cancellation check signals the report run's token, even while retrieval is blocked.
4. The engine has assigned that token to the business object's `ICancellableDataSource.CancellationToken` property before it invokes `GetCars`.
5. The token's wait handle wakes the simulated retrieval wait. `ThrowIfCancellationRequested` throws `OperationCanceledException`. The sample logs the cancellation and rethrows the exception.

Each car has a three-second simulated I/O wait, not a Reporting timeout. The iterator logs each car, its retrieval time, and the total elapsed time before it yields the car. Cancellation logs the number of cars loaded and the elapsed time. The report viewer may not display partial results while the report processes the sequence. Replace the wait with data-access logic that observes the same token. Do not use `Thread.Sleep`, suppress the cancellation exception, or return an empty list to signal cancellation.

The sample deliberately uses synchronous retrieval. An asynchronous version encountered a runtime task-type validation error on successful completion in the inspected local build; no product validation rules were bypassed to make this example work.

The TRDP stores a CLR type reference to `CarsDataSource` in `ObjectDataSource.DataSource`. The engine creates a new business object instead of sharing one object's mutable token across report runs. The constructor performs no retrieval because token assignment occurs after construction.

The token is not an ObjectDataSource method parameter, a report parameter, or an ASP.NET Core request-abort token. Static retrieval methods do not receive an instance token. Design-time and Open Client resolution do not provide a usable report-cancellation token.

## Verification

Run the business-object checks after the build:

```powershell
dotnet run --project .\Tests --no-build
```

With the service still running and its output captured, run the REST checks in another PowerShell terminal:

```powershell
$serviceLog = Join-Path $env:TEMP 'cars-cancellation-service.log'
.\Tests\Verify-RestCancellation.ps1 -ServiceLogPath $serviceLog
```

For the .NET Framework host, use its service URL and log path:

```powershell
$serviceLog = Join-Path $env:TEMP 'cars-cancellation-framework-service.log'
.\Tests\Verify-RestCancellation.ps1 -ServiceUrl 'http://localhost:5268' -ServiceLogPath $serviceLog
```

The REST checks wait for the first car, cancel one document, confirm its cancellation message, and verify that an independent document still renders all seven cars. A fresh document must also succeed after cancellation. The script uses unique parameter values and `useCache: false` to prevent cached results from bypassing retrieval.

## Publication Gate

Before distributing the sample, confirm that version `20.3.26.1216` is publicly available, or update the package version to a public release with both changes and repeat the checks.

Do not publish the accompanying KB as generally available until that version and the final public sample location are confirmed.

## See Also

Refer to these resources:

- [ObjectDataSource component](https://docs.telerik.com/reporting/designing-reports/connecting-to-data/data-source-components/objectdatasource-component/overview)
- [Hosting the Reporting REST Service with controllers](https://docs.telerik.com/reporting/embedding-reports/host-the-report-engine-remotely/asp.net-core-web-api-implementation/host-reports-service-in-.net-with-controllers)
- [Release Document REST request](https://docs.telerik.com/reporting/embedding-reports/host-the-report-engine-remotely/rest-api-reference/documents-api/release-document)
