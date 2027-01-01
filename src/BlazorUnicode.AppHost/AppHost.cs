var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("blazorunicode-server", "../BlazorUnicodeServer/BlazorUnicodeServer.csproj")
    .WithHttpHealthCheck("/health")
    .WithExternalHttpEndpoints();

builder.Build().Run();
