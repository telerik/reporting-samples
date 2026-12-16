using System.Text.Json;
using Telerik.Reporting;
using Telerik.Reporting.Services;

namespace OrderedBlocks;

public sealed record BlockSelection(string ReportType, string Label);
public sealed record BlocksPayload(List<BlockSelection> Blocks);

public sealed class BlocksReportSourceResolver : IReportSourceResolver
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public ReportSource Resolve(string reportId, OperationOrigin operationOrigin,
        IDictionary<string, object> currentParameterValues)
    {
        if (string.IsNullOrWhiteSpace(reportId) || reportId.Length > 4096)
            throw new ArgumentException("The report identifier must be a JSON payload of at most 4096 characters.", nameof(reportId));

        BlocksPayload payload;
        try
        {
            payload = JsonSerializer.Deserialize<BlocksPayload>(reportId, JsonOptions)
                ?? throw new ArgumentException("The report payload is required.", nameof(reportId));
        }
        catch (JsonException ex)
        {
            throw new ArgumentException("The report identifier must contain a valid blocks payload.", nameof(reportId), ex);
        }

        if (payload.Blocks is null || payload.Blocks.Count is < 1 or > 10)
            throw new ArgumentException("Select between 1 and 10 blocks.", nameof(reportId));

        foreach (var block in payload.Blocks)
        {
            if (block is null || (block.ReportType != "Invoice" && block.ReportType != "Dashboard"))
                throw new ArgumentException("Each block must have a known report type: Invoice or Dashboard.", nameof(reportId));
            if (block.Label is null || block.Label.Length > 100)
                throw new ArgumentException("Each block needs a label of at most 100 characters.", nameof(reportId));
        }

        // The resolver can be called several times for the same report, not only to generate the document.
        return new InstanceReportSource { ReportDocument = new BlocksReport(payload.Blocks) };
    }
}
