using Microsoft.Extensions.Options;
using Reimaginate.DataHub.SharedModels.Core;
using Reimaginate.DataHub.SharedModels.Core.Models.Events;
using Reimaginate.DataHub.SharedModels.Requests.Client;
using Reimaginate.Mediator;

namespace Reimaginate.DataHub.Agent.Requests.Internal.SendMergeSuccessesToDataHub;

public class SendMergeSuccessesToDataHubRequestHandler(IDataHubClient dataHubClient, IOptions<DataHubAgentConfig> ticketingAgentOptions)
    : IHandler<SendMergeSuccessesToDataHubRequest, NullResponse>
{
    public async Task<NullResponse> HandleAsync(SendMergeSuccessesToDataHubRequest request, CancellationToken cancellationToken)
    {
        await dataHubClient.PostRequestAsync<RegisterMergeSuccessesRequest, NullResponse>(new RegisterMergeSuccessesRequest()
        {
            MergeSuccesses = request.Successes.Select(s => new MergeSuccess()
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