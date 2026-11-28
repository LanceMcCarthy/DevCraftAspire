var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis("cache");

var seq = builder.AddSeq("seq");

var apiService = builder.AddDotnetProject(
        "apiservice",
        "../DevCraftAspire.ApiService/DevCraftAspire.ApiService.csproj")
    .WithReference(seq)
    .WithExternalHttpEndpoints();

builder.AddDotnetProject(
        "webfrontend",
        "../DevCraftAspire.Web/DevCraftAspire.Web.csproj")
    .WithReference(cache)
    .WithReference(apiService)
    .WithReference(seq)
    .WithExternalHttpEndpoints();

builder.Build().Run();
