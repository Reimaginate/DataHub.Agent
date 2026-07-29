using Microsoft.Extensions.Options;
using Reimaginate.DataHub.Agent.Requests.Internal.ProcessEntityMerge;
using Reimaginate.DataHub.SharedModels.Core;
using Reimaginate.Mediator;
using Reimaginate.ProcessingLockService;
using Reimaginate.ProcessingLockService.Abstractions;

namespace Reimaginate.DataHub.Agent.Requests.Internal.MergeEntities;

public class MergeEntitiesRequestHandler<TSrcEntity, TDataHubEntity>(IOptions<DataHubAgentConfig> agentOptions, IMediator mediator, IProcessingLockService processingLockService)
    : IHandler<MergeEntitiesRequest<TSrcEntity, TDataHubEntity>, ProcessEntityMergeResponse>
    where TSrcEntity : DataSourceEntity
    where TDataHubEntity : DataHubEntity
{
    public async Task<ProcessEntityMergeResponse> HandleAsync(MergeEntitiesRequest<TSrcEntity, TDataHubEntity> request, CancellationToken cancellationToken)
    {
        if (!request.Entities?.Any() ?? false) return new ProcessEntityMergeResponse();

        List<ProcessingLock> srcEntityLocks = null;

        try
        {
            var dataSource = request.DataSourceOverride ?? agentOptions.Value.DataSource;
            var entityIds = request.Entities!.Select(s => request.IdFunc(s)).Distinct().ToList();
            var getLocksResponse = await processingLockService.WaitForLocksAsync(entityIds.Select(s => $"entities/{dataSource}/{typeof(TSrcEntity).Name}/{s}").ToList(), request.CorrelationId, cancellationToken).ConfigureAwait(false);
            getLocksResponse.ThrowIfUnsuccessful();
            srcEntityLocks = getLocksResponse.Result;


            var mergeSrcEntitiesResponse = (await mediator.TrySend<ProcessEntityMergeResponse>(new ProcessEntityMergeRequest<TSrcEntity, TDataHubEntity>()
            {
                SrcEntities = request.Entities,
                DependencyTree = request.DependencyTree,
                GetSpecificEntitiesFunc = request.GetSpecificEntitiesFunc,
                IdFunc = request.IdFunc,
                CorrelationId = request.CorrelationId,
                SourceEntityTypeOverride = request.SourceEntityTypeOverride,
                DataSourceOverride = request.DataSourceOverride,
                LastUpdated = request.LastUpdated,
                Cache = request.Cache
            }, cancellationToken)) switch { { Item2: { } exception } => throw exception, { Item1: var mediatorResultValue } => mediatorResultValue };

            return mergeSrcEntitiesResponse;
        }
        finally
        {
            if (srcEntityLocks != null) await processingLockService.ReleaseLocksAsync(srcEntityLocks, cancellationToken);
        }
    }
}
