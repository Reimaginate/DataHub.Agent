using Microsoft.Extensions.Configuration;

namespace Reimaginate.DataHub.Agent.TestFramework;

public static class AgentTestConfiguration
{
    public static IConfigurationRoot Build(
        Type userSecretsMarkerType,
        string? basePath = null,
        string appSettingsFileName = "appsettings.json",
        Action<IConfigurationBuilder>? configure = null)
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(basePath ?? Directory.GetCurrentDirectory())
            .AddJsonFile(appSettingsFileName, optional: true, reloadOnChange: false)
            .AddUserSecrets(userSecretsMarkerType.Assembly, optional: true)
            .AddEnvironmentVariables();

        configure?.Invoke(builder);
        return builder.Build();
    }

    public static IConfigurationRoot Build<TUserSecretsMarker>(
        string? basePath = null,
        string appSettingsFileName = "appsettings.json",
        Action<IConfigurationBuilder>? configure = null)
        where TUserSecretsMarker : class
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(basePath ?? Directory.GetCurrentDirectory())
            .AddJsonFile(appSettingsFileName, optional: true, reloadOnChange: false)
            .AddUserSecrets<TUserSecretsMarker>(optional: true)
            .AddEnvironmentVariables();

        configure?.Invoke(builder);
        return builder.Build();
    }
}
