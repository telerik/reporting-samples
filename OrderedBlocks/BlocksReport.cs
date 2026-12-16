using System.Text.Json;
using Telerik.Reporting;
using Telerik.Reporting.Drawing;

namespace OrderedBlocks;

public sealed record BlockSelection(string ReportType, string Label);

public sealed class BlocksReport : Report
{
    public const string ReportId = "BlocksReport";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public BlocksReport()
    {
        Name = ReportId;
        Width = Unit.Inch(6.5);
        ReportParameters.Add(new ReportParameter
        {
            Name = "Blocks",
            Type = ReportParameterType.String,
            Visible = false,
            Value = """[{"reportType":"Invoice","label":"Order A-100"},{"reportType":"Dashboard","label":"Quarterly overview"}]"""
        });

        var detail = new DetailSection { Name = "detail", Height = Unit.Inch(1) };
        Items.Add(detail);

        var list = new Telerik.Reporting.List
        {
            Name = "listBlocks",
            Size = new SizeU(Unit.Inch(6.5), Unit.Inch(1))
        };
        // The List keeps the order of the parsed array, so no sorting is needed.
        list.Bindings.Add(new Binding("DataSource", "= ParseBlocks(Parameters.Blocks.Value)"));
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

    public static BlockSelection[] ParseBlocks(string json)
    {
        if (string.IsNullOrWhiteSpace(json) || json.Length > 4096)
            throw new ArgumentException("The Blocks parameter must be a JSON array of at most 4096 characters.", nameof(json));

        BlockSelection[]? blocks;
        try
        {
            blocks = JsonSerializer.Deserialize<BlockSelection[]>(json, JsonOptions);
        }
        catch (JsonException ex)
        {
            throw new ArgumentException("The Blocks parameter must contain a valid JSON array.", nameof(json), ex);
        }

        if (blocks is null || blocks.Length is < 1 or > 10)
            throw new ArgumentException("Select between 1 and 10 blocks.", nameof(json));

        foreach (var block in blocks)
        {
            if (block is null || (block.ReportType != "Invoice" && block.ReportType != "Dashboard"))
                throw new ArgumentException("Each block must have a known report type: Invoice or Dashboard.", nameof(json));
            if (block.Label is null || block.Label.Length > 100)
                throw new ArgumentException("Each block needs a label of at most 100 characters.", nameof(json));
        }

        return blocks;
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
        // Parameter values that start with "=" are expressions. The engine evaluates
        // the mapping, and the child report evaluates the result again, so wrap
        // the label in two quoted string literals.
        source.Parameters.Add("Label", ToLiteralExpression(ToLiteralExpression(label)));
        return source;
    }

    static string ToLiteralExpression(string text) => "=\"" + text.Replace("\"", "\"\"") + "\"";
}
