using Microsoft.Extensions.Options;
using Reimaginate.DataHub.SharedModels.Core;
using Reimaginate.DataHub.SharedModels.Core.Models.Events;
using Reimaginate.DataHub.SharedModels.Requests.Client;
using Reimaginate.Mediator;

namespace Reimaginate.DataHub.Agent.Requests.Internal.SendSyncSuccessesToDataHub;

public class SendSyncSuccessesToDataHubRequestHandler(IDataHubClient dataHubClient, IOptions<DataHubAgentConfig> ticketingAgentOptions)
    : IHandler<SendSyncSuccessesToDataHubRequest, NullResponse>
{
    public async Task<NullResponse> HandleAsync(SendSyncSuccessesToDataHubRequest request, CancellationToken cancellationToken)
    {
        await dataHubClient.PostRequestAsync<RegisterSyncSuccessesRequest, NullResponse>(new RegisterSyncSuccessesRequest()
        {
            SyncSuccesses = request.Successes.Select(s => new SyncSuccess()
            {
                AgentId = ticketingAgentOptions.Value.AgentId,
                DataSource = ticketingAgentOptions.Value.DataSource,
                DataHubEntityType = s.DataHubEntityType,
                DataHubEntityId = s.DataHubEntityId,
                SourceEntityType = s.SourceEntityType,
                SourceEntityId = s.SourceEntityId,
                Timestamp = DateTimeOffset.Now
            }).ToList()
        }, cancellationToken).ConfigureAwait(false);

        return new NullResponse();
    }
}