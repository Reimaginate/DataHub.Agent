using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using Reimaginate.DataHub.Agent.Helpers;
using Reimaginate.DataHub.Agent.Requests.Internal.MergeReferencedEntities;
using Reimaginate.DataHub.SharedModels.Attributes;
using Reimaginate.DataHub.SharedModels.Core;
using Reimaginate.DataHub.SharedModels.Requests.Client;
using Reimaginate.Mapper;
using Reimaginate.Mediator;

namespace Reimaginate.DataHub.Agent.Requests.Internal.ProcessEntityMerge;

public class ProcessEntityMergeRequestHandler<TSrcEntity, TDataHubEntity>(IOptions<DataHubAgentConfig> config, IDataHubClient dataHubClient, IMediator mediator, IMapper mapper)
    : IHandler<ProcessEntityMergeRequest<TSrcEntity, TDataHubEntity>, ProcessEntityMergeResponse>
    where TSrcEntity : DataSourceEntity
    where TDataHubEntity : DataHubEntity
{
    public async Task<ProcessEntityMergeResponse> HandleAsync(ProcessEntityMergeRequest<TSrcEntity, TDataHubEntity> request, CancellationToken cancellationToken)
    {
        if (!request.SrcEntities?.Any() ?? false) return new ProcessEntityMergeResponse() { Results = new List<MergeEntityResult>() };

        var entityTypeName = request.SourceEntityTypeOverride ?? typeof(TSrcEntity).Name;
        var dataSource = request.DataSourceOverride ?? config.Value.DataSource;

        var mappedSrcEntities = request.Cache == null
            ? await mapper.MapAsync<List<TSrcEntity>, List<TDataHubEntity>>(request.SrcEntities!, cancellationToken).ConfigureAwait(false)
            : await mapper.MapAsync<List<TSrcEntity>, List<TDataHubEntity>>(request.SrcEntities!, cancellationToken, request.Cache).ConfigureAwait(false);

        mappedSrcEntities.ForEach(entity =>
        {
            entity.createdOn ??= request.LastUpdated;
            entity.lastUpdated ??= request.LastUpdated;
        });

        var externalEntityReferences = mappedSrcEntities.Select(entity => JObject.FromObject(entity).Descendants().OfType<JObject>()
            .Where(w => w.ContainsKey("@Tag") && w.Value<string>("@Tag") == nameof(ExternalEntityReference))
            .ToList()).SelectMany(entityRefs => entityRefs.Select(entityRef => entityRef.ToObjectIgnoreErrors<ExternalEntityReference>())).DistinctBy(d => $"{d!.DataSource}_{d.EntityType}_{d.SourceEntityType}_{d.EntityId}").ToList();

        List<ResolvedEntityReference> resolvedEntityRefs = null;

        if (externalEntityReferences.Any())
        {
            var mergeReferencedEntitiesResponse = (await mediator.TrySend<MergeReferencedEntitiesResponse>(new MergeReferencedEntitiesRequest<TSrcEntity, TDataHubEntity>()
            {
                ReferencedEntities = externalEntityReferences!,
                CorrelationId = request.CorrelationId!,
                DependencyTree = request.DependencyTree!,
                GetSpecificEntitiesFunc = request.GetSpecificEntitiesFunc,
                IdFunc = request.IdFunc
            }, cancellationToken)) switch { { Item2: { } exception } => throw exception, { Item1: var mediatorResultValue } => mediatorResultValue };

            resolvedEntityRefs = mergeReferencedEntitiesResponse.ResolvedEntityReferences;
        }

        var mergeRequests = mappedSrcEntities.Select(s =>
               {
                   var dataHubEntityJObject = JObject.FromObject(s);
                   var entityRefs = dataHubEntityJObject.ExtractExternalEntityReferenceTokens();

                   foreach (var entityRef in entityRefs)
                   {
                       var resolvedEntity = resolvedEntityRefs?.FirstOrDefault(f => f.SourceEntityReference.EntityId == entityRef.Value<string>(nameof(ExternalEntityReference.EntityId)));
                       if (resolvedEntity != null)
                       {
                           entityRef.Replace(JObject.FromObject(new EntityReference()
                           {
                               EntityType = resolvedEntity.DataHubEntityReference.EntityType,
                               EntityId = resolvedEntity.DataHubEntityReference.EntityId
                           }));
                       }
                   }

                   return new MergeEntityRequest()
                   {
                       DataSource = dataSource,
                       DataHubEntityType = typeof(TDataHubEntity).Name,
                       SourceEntityType = entityTypeName,
                       SourceEntityId = s.id,
                       Data = dataHubEntityJObject
                   };
               }).ToList();

        MergeEntitiesResponse response;

        var doNotTrackAttributes = typeof(TDataHubEntity).GetCustomAttributes(typeof(DoNotTrackAttribute), true);
        if (doNotTrackAttributes.Any(a => ((DoNotTrackAttribute)a).DoNotTrack))
        {
            response = await dataHubClient.PostRequestAsync<MergeUntrackedEntitiesRequest, MergeEntitiesResponse>(new MergeUntrackedEntitiesRequest()
            {
                DataSource = dataSource,
                Requests = mergeRequests
            }, cancellationToken);
        }
        else
        {
            response = await dataHubClient.PostRequestAsync<MergeEntitiesRequest, MergeEntitiesResponse>(new MergeEntitiesRequest()
            {
                DataSource = dataSource,
                Requests = mergeRequests
            }, cancellationToken);
        }

        return new ProcessEntityMergeResponse()
        {
            Results = response.Results
        };
    }
}



