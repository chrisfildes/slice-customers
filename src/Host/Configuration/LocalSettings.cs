namespace ApiHost.Configuration;

/// <summary>
/// Loads appsettings.{Environment}.local.json from the content root. The file is git-ignored and holds every
/// environment value and secret for this machine (connection strings, broker credentials, endpoints, base URLs).
/// scripts/init-local.sh creates it from the tracked appsettings.{Environment}.local.example.json.
/// </summary>
internal static class LocalSettings
{
    /// <summary>Set to false (for example LocalSettings__Enabled=false) to skip the file, as the integration tests do.</summary>
    public const string EnabledKey = "LocalSettings:Enabled";

    public static WebApplicationBuilder AddLocalSettings(this WebApplicationBuilder builder, string[] args)
    {
        if (string.Equals(builder.Configuration[EnabledKey], "false", StringComparison.OrdinalIgnoreCase))
            return builder;

        builder.Configuration
            .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.local.json", optional: true, reloadOnChange: true)
            // Added again so environment variables and command-line arguments still win over the local file
            .AddEnvironmentVariables()
            .AddCommandLine(args);

        return builder;
    }
}
