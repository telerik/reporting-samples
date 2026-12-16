using System.Drawing;
using Telerik.Reporting;
using Telerik.Reporting.Drawing;

namespace OrderedBlocks;

// These are the concrete CLR report classes referenced by the resolver, not TRDP files.
public sealed class Invoice : Report
{
    public Invoice() => BlockReportLayout.Initialize(this, "Invoice", "Invoice details");
}

public sealed class Dashboard : Report
{
    public Dashboard() => BlockReportLayout.Initialize(this, "Dashboard", "Dashboard summary");
}

internal static class BlockReportLayout
{
    public static void Initialize(Report report, string name, string title)
    {
        report.Name = name;
        report.Width = Unit.Inch(6.5);
        report.ReportParameters.Add(new ReportParameter
        {
            Name = "Label",
            Type = ReportParameterType.String,
            Value = ""
        });
        var detail = new DetailSection { Name = "detail", Height = Unit.Inch(0.7) };
        var heading = new TextBox
        {
            Name = "heading",
            Value = title,
            Size = new SizeU(Unit.Inch(6.5), Unit.Inch(0.3))
        };
        heading.Style.Font.Bold = true;
        heading.Style.Color = Color.DarkBlue;
        var label = new TextBox
        {
            Name = "label",
            Value = "= Parameters.Label.Value",
            Location = new PointU(Unit.Inch(0), Unit.Inch(0.3)),
            Size = new SizeU(Unit.Inch(6.5), Unit.Inch(0.3))
        };
        detail.Items.AddRange(new ReportItemBase[] { heading, label });
        report.Items.Add(detail);
    }
}
