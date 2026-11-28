using DevCraftAspire.Web.Clients;
using Microsoft.AspNetCore.Components;
using Telerik.WebReportDesigner.Blazor;

namespace DevCraftAspire.Web.Components.Pages
{
    public partial class WebReportDesignerPage
    {
        [Inject]
        private ReportsApiClient ReportsClient { get; set; } = default!;

        private string? ApiServiceUrl { get; set; }
        private string TemplateString { get; set; } = string.Empty;

        protected override void OnInitialized()
        {
            var rootUrl = ReportsClient.ServiceBaseUrl;
            this.ApiServiceUrl = $"{rootUrl}/api/reportdesigner";
            this.TemplateString = @$"{rootUrl}/api/reportdesigner/resources/templates/telerikReportViewerTemplate.html";

            base.OnInitialized();
        }
    }
}
