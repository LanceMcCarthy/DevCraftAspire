namespace DevCraftAspire.Web.Clients;

public class ReportsApiClient(HttpClient httpClient, IConfiguration configuration)
{
    public HttpClient ServiceHttpClient => httpClient;

    public string ServiceBaseUrl { get; } = (
        configuration["services:apiservice:https:0"]
        ?? configuration["services:apiservice:http:0"]
        ?? "https://localhost:7443").TrimEnd('/');
}