# Ordered report blocks

This ASP.NET Core sample uses an HTML5 Report Viewer, a Reporting REST service and a custom report-source resolver. Select blocks and change their order with **Move up** and **Move down**; the top block shows only **Move down** and the bottom block only **Move up**. The report refreshes automatically, so there is no update button. Each block has a label passed to the child report as a parameter. Only selected blocks become List rows.

Run from this directory with `dotnet run`, then open the URL printed by ASP.NET Core. The sample requires a Telerik Reporting license and access to the Telerik NuGet feed. The viewer loads jQuery and the Kendo theme from CDNs; internet access is required unless you host those assets locally. The REST service supplies the matching viewer script.

`Invoice` and `Dashboard` are sample CLR report classes in `BlockReports.cs`; they are not built-in Telerik classes and do not automatically map to TRDP files. Replace their sample content with your own reports, or explicitly load a TRDP with a report source if needed. `ParseBlocks` and `CreateBlockReport` only accept the two allowlisted names; never turn untrusted identifiers into arbitrary type names or file paths.

The viewer always opens the `BlocksReport` report and sends the ordered blocks as JSON in its hidden `Blocks` report parameter. `BlocksReportSourceResolver` only accepts the `BlocksReport` identifier and creates a fresh `BlocksReport` on every resolution, since the service may resolve a report multiple times. A List binding calls `ParseBlocks(Parameters.Blocks.Value)`, which validates the JSON and returns one row per selected block in array order. A SubReport binding calls `CreateBlockReport` with that row's type and label. This follows Telerik's [data-dependent subreport binding pattern](https://www.telerik.com/products/reporting/documentation/knowledge-base/change-sub-report-based-on-main-report-s-data).

The service uses the Minimal API hosting approach: `AddTelerikReporting` receives the `ReportServiceConfiguration` with the custom resolver and `UseTelerikReporting` maps the `/api/reports` endpoints, so the project has no `ReportsController` class.

The `Blocks` value is visible to the client and may be logged by the service: do not put secrets or sensitive data in it. This is a local demonstration, not an authenticated or authorized production reporting service; add appropriate access controls, request limits, and production storage before deployment.
