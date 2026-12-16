using Telerik.Reporting;
using Telerik.Reporting.Drawing;

namespace OrderedBlocks;

public sealed class BlocksReport : Report
{
    public BlocksReport(IReadOnlyList<BlockSelection> blocks)
    {
        Name = "BlocksReport";
        Width = Unit.Inch(6.5);
        var detail = new DetailSection { Name = "detail", Height = Unit.Inch(1) };
        Items.Add(detail);

        var list = new Telerik.Reporting.List
        {
            Name = "listBlocks",
            DataSource = blocks.Select((block, index) => new BlockRow(index, block.ReportType, block.Label)).ToArray(),
            Size = new SizeU(Unit.Inch(6.5), Unit.Inch(1))
        };
        list.Sortings.Add(new Sorting("= Fields.Position", SortDirection.Asc));
        list.Body.Columns.Add(new TableBodyColumn(Unit.Inch(6.5)));
        list.Body.Rows.Add(new TableBodyRow(Unit.Inch(1)));
        list.ColumnGroups.Add(new TableGroup { Name = "column" });
        var rowGroup = new TableGroup { Name = "blockRows" };
        rowGroup.Groupings.Add(new Grouping(null));
        list.RowGroups.Add(rowGroup);

        var subreport = new SubReport
        {
            Name = "subBlock",
            Size = new SizeU(Unit.Inch(6.5), Unit.Inch(1))
        };
        subreport.Bindings.Add(new Binding("ReportSource", "= CreateBlockReport(Fields.ReportType, Fields.Label)"));
        list.Body.SetCellContent(0, 0, subreport);
        detail.Items.Add(list);
    }

    public static ReportSource CreateBlockReport(string reportType, string label)
    {
        Report report = reportType switch
        {
            "Invoice" => new Invoice(),
            "Dashboard" => new Dashboard(),
            _ => throw new ArgumentException($"Unknown block type: {reportType}", nameof(reportType))
        };
        var source = new InstanceReportSource { ReportDocument = report };
        source.Parameters.Add("Label", label);
        return source;
    }

    public sealed record BlockRow(int Position, string ReportType, string Label);
}
