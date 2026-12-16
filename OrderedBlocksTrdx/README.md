# Ordered report blocks with TRDX

This ASP.NET Core sample uses an HTML5 Report Viewer, a Reporting REST service, and TRDX report definitions only. No custom report source resolver or report code is required.

`Reports\MainReport.trdx` contains:

* A hidden `Blocks` string parameter that holds the ordered selection as JSON, for example `[{"reportType":"Dashboard","label":"Quarterly overview"},{"reportType":"Invoice","label":"Order A-100"}]`.
* A `JsonDataSource` named `blocksData`, used by the `listBlocks` List. The List binding `DataSource.Source = Parameters.Blocks.Value` replaces the JSON at runtime, so the List renders one row per selected block in array order.
* A SubReport in the List cell. Its binding `ReportSource.Uri = IIf(Fields.reportType = "Dashboard", "Dashboard.trdx", "Invoice.trdx")` selects the child TRDX, and its `Label` parameter mapping passes `Fields.label` as a quoted string literal expression (`= "=""" + Replace(Fields.label, """", """""") + """"`). Without this encoding, a label that starts with `=`, such as `='Changed'`, is evaluated as an expression instead of rendered as entered.

The viewer always opens `MainReport.trdx` and only changes the `Blocks` parameter value. The top block shows only **Move down** and the bottom block shows only **Move up**. The report refreshes automatically when you move a block, select or clear a block, or edit a label and press `Enter` or `Tab`, so there is no update button. The service uses the Minimal API hosting approach, so the project has no `ReportsController` class. `AddTelerikReporting` registers the REST service with a `UriReportSourceResolver` for the `Reports` folder, and `UseTelerikReporting` maps the `/api/reports` endpoints.

Run from this directory with `dotnet run`, or open `OrderedBlocksTrdx.slnx` in Visual Studio and press F5, then open the URL printed by ASP.NET Core. The sample requires a Telerik Reporting license and access to the Telerik NuGet feed. The `Telerik.Reporting.WebServiceDataSource` package provides the JSON data provider. The viewer loads jQuery and the Kendo theme from CDNs; internet access is required unless you host those assets locally.

Select **Move up** on Dashboard to verify the order. Clear one checkbox to show only the selected block, or change a label to verify the child parameter mapping.

The `Blocks` parameter is client-controlled. The `IIf` expression keeps the child report paths inside the report definition, so the client can only choose between the two allowlisted reports. This is a local demonstration, not an authenticated or authorized production reporting service; add appropriate access controls, request limits, and production storage before deployment.
