using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Reimaginate.DataHub.Agent.TestFramework;

public sealed class AgentTestServiceBuilder
{
    private readonly List<Action<IServiceCollection, IConfiguration>> _steps = [];

    public AgentTestServiceBuilder Add(Action<IServiceCollection, IConfiguration> configureServices)
    {
        _steps.Add(configureServices ?? throw new ArgumentNullException(nameof(configureServices)));
        return this;
    }

    public IServiceProvider Build(IConfiguration configuration)
    {
        var services = new ServiceCollection();

        foreach (var step in _steps)
        {
            step(services, configuration);
        }

        return services.BuildServiceProvider();
    }
}
