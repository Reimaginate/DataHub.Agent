using Microsoft.Extensions.Options;
using Reimaginate.DataHub.SharedModels.Core;
using Reimaginate.DataHub.SharedModels.Core.Models.Events;

using Reimaginate.DataHub.SharedModels.Requests.Client;
using Reimaginate.Mediator;

namespace Reimaginate.DataHub.Agent.Requests.Internal.SendMergeFailuresToDataHub;

public class SendMergeFailuresToDataHubRequestHandler(IDataHubClient dataHubClient, IOptions<DataHubAgentConfig> agentConfig)
    : IHandler<SendMergeFailuresToDataHubRequest, NullResponse>
{
    public async Task<NullResponse> HandleAsync(SendMergeFailuresToDataHubRequest request, CancellationToken cancellationToken)
    {
        await dataHubClient.PostRequestAsync<RegisterMergeFailuresRequest, NullResponse>(new RegisterMergeFailuresRequest()
        {
            MergeFailures = request.Failures.Select(s => new MergeFailure()
            {
                DataSource = agentConfig.Value.DataSource,
                DataHubEntityType = s.DataHubEntityType,
                DataHubEntityId = s.DataHubEntityId,
                SourceEntityType = s.SourceEntityType,
                SourceEntityId = s.SourceEntityId,
                AgentId = agentConfig.Value.AgentId,
                FailureReason = s.FailureReason,
                FailureType = string.IsNullOrWhiteSpace(s.MergeOutcome) ? "MergeFailed" : s.MergeOutcome,
                Description = s.FailureReason,
                Timestamp = DateTimeOffset.UtcNow
            }).ToList()
        }, cancellationToken).ConfigureAwait(false);

        return new NullResponse();
    }
}
