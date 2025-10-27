var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices(services =>
    {
        services.AddMcpServer()
            .WithStdioServerTransport()
            .WithToolsFromAssembly();
    })
    .Build();

await host.RunAsync();