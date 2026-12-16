$(function () {
    const list = document.getElementById("blocks");
    const message = document.getElementById("message");

    function selection() {
        return Array.from(list.children)
            .filter(row => row.querySelector('input[type="checkbox"]').checked)
            .map(row => ({ reportType: row.dataset.type, label: row.querySelector(".label").value }));
    }

    function reportSource() {
        return { report: JSON.stringify({ blocks: selection() }), parameters: {} };
    }

    list.addEventListener("click", event => {
        const row = event.target.closest("li");
        if (!row) return;
        if (event.target.classList.contains("up") && row.previousElementSibling)
            list.insertBefore(row, row.previousElementSibling);
        if (event.target.classList.contains("down") && row.nextElementSibling)
            list.insertBefore(row.nextElementSibling, row);
    });

    $("#reportViewer").telerik_ReportViewer({
        serviceUrl: "/api/reports/",
        reportSource: reportSource(),
        viewMode: telerikReportViewer.ViewModes.INTERACTIVE,
        scaleMode: telerikReportViewer.ScaleModes.SPECIFIC,
        scale: 1.0
    });

    document.getElementById("update").addEventListener("click", () => {
        if (selection().length === 0) {
            message.textContent = "Select at least one block.";
            return;
        }
        message.textContent = "";
        $("#reportViewer").data("telerik_ReportViewer").reportSource(reportSource());
    });
});
