using Microsoft.Extensions.Options;
using Reimaginate.DataHub.SharedModels.Core;
using Reimaginate.Mediator;

namespace Reimaginate.DataHub.Agent.Requests.Internal.GetSyncMarker;

public class GetSyncMarkerRequestHandler<TEntity>(IDataHubClient dataHubClient, IOptions<DataHubAgentConfig> agentConfig)
    : IHandler<GetSyncMarkerRequest<TEntity>, GetSyncMarkerResponse<TEntity>>
    where TEntity : DataSourceEntity
{
    public async Task<GetSyncMarkerResponse<TEntity>> HandleAsync(GetSyncMarkerRequest<TEntity> request, CancellationToken cancellationToken)
    {
        var dataHubRequest = new SharedModels.Requests.Client.GetSyncMarkerRequest()
        {
            AgentId = agentConfig.Value.AgentId,
            DataSource = agentConfig.Value.DataSource,
            DataHubEntityType = typeof(TEntity).Name,
            DefaultValue = request.DefaultValue
        };


        var orchestratorResponse = await dataHubClient.PostRequestAsync<SharedModels.Requests.Client.GetSyncMarkerRequest, SharedModels.Requests.Client.GetSyncMarkerResponse>(dataHubRequest, cancellationToken).ConfigureAwait(false);

        return new GetSyncMarkerResponse<TEntity>()
        {
            SyncMarker = orchestratorResponse.SyncMarker
        };
    }
}