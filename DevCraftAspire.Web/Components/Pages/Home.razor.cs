using DevCraftAspire.Web.Clients;
using Microsoft.AspNetCore.Components;
using Telerik.ReportViewer.Blazor;

namespace DevCraftAspire.Web.Components.Pages;

public partial class Home
{
    [Inject]
    private ReportsApiClient ReportsClient { get; set; } = default!;

    private string? ApiServiceUrl { get; set; }
    private ReportViewer? ReportViewer1 { get; set; }
    private ReportSourceOptions MyReportSource { get; set; } = new() { Report = "BarcodesReport.trdp" };

    protected override void OnInitialized()
    {
        this.ApiServiceUrl = $"{ReportsClient.ServiceBaseUrl}/reports";
        base.OnInitialized();
    }
}