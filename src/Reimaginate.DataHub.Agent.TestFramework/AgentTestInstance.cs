namespace Reimaginate.DataHub.Agent.TestFramework;

public sealed class AgentTestInstance
{
    public AgentTestInstance(string agentName, DateTimeOffset? timestamp = null)
    {
        if (string.IsNullOrWhiteSpace(agentName))
        {
            throw new ArgumentException("Agent name is required.", nameof(agentName));
        }

        var safeName = new string(agentName.Select(c => char.IsLetterOrDigit(c) ? c : '_').ToArray());
        var now = timestamp ?? DateTimeOffset.UtcNow;
        Id = $"{safeName}_{now:yyyyMMddHHmmssfff}_{Guid.NewGuid():N}";
    }

    public string Id { get; }
}
