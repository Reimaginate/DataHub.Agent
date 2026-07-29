using Microsoft.Extensions.Options;
using Reimaginate.DataHub.SharedModels.Core;
using Reimaginate.Mediator;

namespace Reimaginate.DataHub.Agent.Requests.Internal.GetMergeMarker;

public class GetMergeMarkerRequestHandler<TEntity>(IDataHubClient dataHubClient, IOptions<DataHubAgentConfig> agentConfig)
    : IHandler<GetMergeMarkerRequest<TEntity>, GetMergeMarkerResponse>
    where TEntity : DataSourceEntity
{
    public async Task<GetMergeMarkerResponse> HandleAsync(GetMergeMarkerRequest<TEntity> request, CancellationToken cancellationToken)
    {
        var dataHubRequest = new SharedModels.Requests.Client.GetMergeMarkerRequest()
        {
            AgentId = agentConfig.Value.AgentId,
            DataSource = agentConfig.Value.DataSource,
            SourceEntityType = typeof(TEntity).Name,
            DefaultValue = request.DefaultValue
        };


        var response = await dataHubClient.PostRequestAsync<SharedModels.Requests.Client.GetMergeMarkerRequest, SharedModels.Requests.Client.GetMergeMarkerResponse>(dataHubRequest, cancellationToken).ConfigureAwait(false);

        return new GetMergeMarkerResponse()
        {
            MergeMarker = response.MergeMarker
        };
    }
}

public class GetMergeMarkerRequestHandler(IDataHubClient dataHubClient, IOptions<DataHubAgentConfig> agentConfig)
    : IHandler<GetMergeMarkerRequest, GetMergeMarkerResponse>
{
    public async Task<GetMergeMarkerResponse> HandleAsync(GetMergeMarkerRequest request, CancellationToken cancellationToken)
    {
        var dataHubRequest = new SharedModels.Requests.Client.GetMergeMarkerRequest()
        {
            AgentId = agentConfig.Value.AgentId,
            DataSource = agentConfig.Value.DataSource,
            SourceEntityType = request.SourceEntityType,
            DefaultValue = request.DefaultValue
        };


        var response = await dataHubClient.PostRequestAsync<SharedModels.Requests.Client.GetMergeMarkerRequest, SharedModels.Requests.Client.GetMergeMarkerResponse>(dataHubRequest, cancellationToken).ConfigureAwait(false);

        return new GetMergeMarkerResponse()
        {
            MergeMarker = response.MergeMarker
        };
    }
}