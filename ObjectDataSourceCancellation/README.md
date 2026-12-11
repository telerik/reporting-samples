# Canceling Cars Data Retrieval

This preview sample demonstrates cooperative cancellation in an ObjectDataSource business object. An ASP.NET Core Reporting REST Service hosts the text-only `Cars.trdp` report in the HTML5 Report Viewer.

> **Preview requirement:** Use a compatible local Telerik Reporting build that contains `ICancellableDataSource` and the REST engine's periodic cancellation check. A public package containing both changes has not been established. The published `20.2.26.1027` and `20.3.26.1110` engine assemblies inspected for this example do not contain the interface.

## Prerequisites

Prepare the following prerequisites:

- Windows and the .NET 10 SDK. This example was validated on Windows.
- A Telerik Reporting license and access to the Telerik NuGet feed, or the required cached packages. Configure licensing and feed credentials outside the repository.
- A **matching monolithic build** of `Telerik.Reporting.dll` and `Telerik.Reporting.Services.AspNetCore.dll` from the feature sources. Place both assemblies in one directory. Do not mix the local engine with a published REST adapter or use the split development assemblies.
- Internet access for the viewer's jQuery and Kendo theme assets. The viewer script itself comes from the REST Service.

The local build must embed the matching HTML5 viewer resources and use the normal merged-engine build configuration. The sample does not patch or build the product repository.

## Projects

The solution contains these projects:

- `CarsLibrary`: The seven Cars records and cancel-aware business object.
- `ViewerService`: The Reporting REST Service, `Reports\Cars.trdp`, a resolver restricted to that report, and an HTML5 viewer.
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

From this sample directory, set the path to the compatible local build and build the solution:

```powershell
$buildDirectory = 'C:\Builds\ReportingCancellation'
dotnet build .\ObjectDataSourceCancellation.sln "-p:ReportingBuildDirectory=$buildDirectory"
```

In local-preview mode, `Directory.Build.targets` replaces only the engine and REST adapter package assemblies with the local assemblies. It retains the packages' transitive dependencies. The default `TelerikReportingVersion` value, `20.2.26.1027`, supplies the dependency baseline; it does **not** identify a released version with cancellation support.

If the compatible build needs a different dependency baseline, pass `-p:TelerikReportingVersion=<matching-version>` as well. Keep the native dependencies and managed dependencies compatible with the supplied build.

Start the already-built service and capture its output:

```powershell
$serviceLog = Join-Path $env:TEMP 'cars-cancellation-service.log'
dotnet run --project .\ViewerService --no-build 2>&1 |
    Tee-Object -FilePath $serviceLog
```

Open `http://127.0.0.1:5267`. The service listens only on loopback by default and is a development example, not a production hosting configuration.

## Reproducing Cancellation

Use the following procedure to verify the behavior:

1. Open the viewer and wait for `Cars retrieval <run-id>: started (instance <instance-id>).` in the server output.
2. Select **Stop** in the viewer toolbar before the 30-second delay finishes.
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

The 30-second wait is simulated I/O, not a Reporting timeout. Replace the wait with data-access logic that observes the same token. Do not use `Thread.Sleep`, suppress the cancellation exception, or return an empty list to signal cancellation.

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

The REST checks wait for the data-source start message, cancel one document, confirm its cancellation message, and verify that an independent document still renders all seven cars. A fresh document must also succeed after cancellation. The script uses unique parameter values and `useCache: false` to prevent cached results from bypassing retrieval.

## Publication Gate

Before distributing a package-only sample, identify a public version with both changes, set `TelerikReportingVersion` to that version, and repeat the checks without `ReportingBuildDirectory`. The current default build intentionally fails without a local build directory instead of compiling against an engine that lacks the interface.

Do not publish the accompanying KB as generally available until that version and the final public sample location are confirmed.

## See Also

Refer to these resources:

- [ObjectDataSource component](https://docs.telerik.com/reporting/designing-reports/connecting-to-data/data-source-components/objectdatasource-component/overview)
- [Hosting the Reporting REST Service with controllers](https://docs.telerik.com/reporting/embedding-reports/host-the-report-engine-remotely/asp.net-core-web-api-implementation/host-reports-service-in-.net-with-controllers)
- [Release Document REST request](https://docs.telerik.com/reporting/embedding-reports/host-the-report-engine-remotely/rest-api-reference/documents-api/release-document)
