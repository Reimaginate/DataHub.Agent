using Microsoft.Extensions.Options;
using Reimaginate.DataHub.SharedModels.Core;
using Reimaginate.DataHub.SharedModels.Core.Models.Events;
using Reimaginate.DataHub.SharedModels.Requests.Client;
using Reimaginate.Mediator;

namespace Reimaginate.DataHub.Agent.Requests.Internal.SendSyncFailuresToDataHub;

public class SendSyncFailuresToDataHubRequestHandler(IDataHubClient dataHubClient, IOptions<DataHubAgentConfig> ticketingAgentOptions)
    : IHandler<SendSyncFailuresToDataHubRequest, NullResponse>
{
    public async Task<NullResponse> HandleAsync(SendSyncFailuresToDataHubRequest request, CancellationToken cancellationToken)
    {
        await dataHubClient.PostRequestAsync<RegisterSyncFailuresRequest, NullResponse>(new RegisterSyncFailuresRequest()
        {
            SyncFailures = request.Failures?.Select(s => new SyncFailure()
            {
                DataSource = ticketingAgentOptions.Value.DataSource,
                DataHubEntityType = s.DataHubEntityType,
                DataHubEntityId = s.DataHubEntityId,
                SourceEntityType = s.SourceEntityType,
                SourceEntityId = s.SourceEntityId,
                AgentId = ticketingAgentOptions.Value.AgentId,
                FailureReason = s.FailureReason,
                FailureType = s.FailureReason,
                Description = s.FailureReason,
                Timestamp = DateTimeOffset.Now
            }).ToList() ?? new List<SyncFailure>()
        }, cancellationToken).ConfigureAwait(false);

        return new NullResponse();
    }
}