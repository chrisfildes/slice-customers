using System.Reflection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.SqlServer.Dac;
using Testcontainers.MsSql;
using Testcontainers.RabbitMq;

namespace Host.IntegrationTests.Infrastructure;

/// <summary>
/// Runs the Host against SQL Server and RabbitMQ in Testcontainers. Every setting the Host needs is set here,
/// and the developer's git-ignored local settings file is not read, so the tests run the same on every machine and in CI.
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string DatabaseName = "IntegrationTests";

    private readonly MsSqlContainer _sql = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

    private readonly RabbitMqContainer _rabbitMq = new RabbitMqBuilder("rabbitmq:4-management").Build();

    static ApiFactory()
    {
        // Read by Program before the factory's own settings apply, so it is an environment variable
        Environment.SetEnvironmentVariable("LocalSettings__Enabled", "false");
    }

    public string ConnectionString =>
        new SqlConnectionStringBuilder(_sql.GetConnectionString()) { InitialCatalog = DatabaseName }.ConnectionString;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.UseSetting("Authentication:Enabled", "false");
        builder.UseSetting("RateLimiting:PermitLimit", "1000000");
        builder.UseSetting("IntegrationEvents:Transport", "RabbitMq");
        builder.UseSetting("IntegrationEvents:RabbitMq:ConnectionString", _rabbitMq.GetConnectionString());
        builder.UseSetting("IntegrationEvents:Retry:BaseDelaySeconds", "1");
        builder.UseSetting("IntegrationEvents:Retry:MaxDelaySeconds", "1");
        builder.UseSetting("OTEL_EXPORTER_OTLP_ENDPOINT", "");  // no collector in tests: telemetry export stays off

        // Module settings: one connection string per module, and short outbox and inbox intervals
        builder.UseSetting("ConnectionStrings:CustomersDb", ConnectionString);

        ConfigureTestHost(builder);
    }

    protected virtual void ConfigureTestHost(IWebHostBuilder builder)
    {
    }

    public async ValueTask InitializeAsync()
    {
        await Task.WhenAll(_sql.StartAsync(), _rabbitMq.StartAsync());
        await Task.Run(() => DeploySchema(DatabaseName));
    }

    private void DeploySchema(string databaseName)
    {
        var dacpacPath = typeof(ApiFactory).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .Single(a => a.Key == "DacpacPath").Value!;

        if (!File.Exists(dacpacPath))
            throw new FileNotFoundException("Build the database project first.", dacpacPath);

        using var dacpac = DacPackage.Load(dacpacPath);

        new DacServices(_sql.GetConnectionString()).Deploy(
            dacpac, databaseName, upgradeExisting: true, new DacDeployOptions { BlockOnPossibleDataLoss = false });
    }

    public override async ValueTask DisposeAsync()
    {
        await _sql.DisposeAsync();
        await _rabbitMq.DisposeAsync();
        await base.DisposeAsync();
    }
}
