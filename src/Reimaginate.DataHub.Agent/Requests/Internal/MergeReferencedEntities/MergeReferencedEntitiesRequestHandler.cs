using Microsoft.Extensions.Options;
using Reimaginate.DataHub.Agent.Requests.Internal.MergeEntities;
using Reimaginate.DataHub.Agent.Requests.Internal.ProcessEntityMerge;
using Reimaginate.DataHub.SharedModels.Constants;
using Reimaginate.DataHub.SharedModels.Core;
using Reimaginate.DataHub.SharedModels.Requests.Client;
using Reimaginate.Mediator;

namespace Reimaginate.DataHub.Agent.Requests.Internal.MergeReferencedEntities;

public class MergeReferencedEntitiesRequestHandler<TSrcEntityAssemblyMarker, TDataHubAssemblyMarker>(IOptions<DataHubAgentConfig> config, IDataHubClient dataHubClient, IMediator mediator)
    : IHandler<MergeReferencedEntitiesRequest<TSrcEntityAssemblyMarker, TDataHubAssemblyMarker>, MergeReferencedEntitiesResponse>
    where TSrcEntityAssemblyMarker : DataSourceEntity
    where TDataHubAssemblyMarker : DataHubEntity
{
    public async Task<MergeReferencedEntitiesResponse> HandleAsync(MergeReferencedEntitiesRequest<TSrcEntityAssemblyMarker, TDataHubAssemblyMarker> request, CancellationToken cancellationToken)
    {
        var referencedEntities = request.ReferencedEntities;

        var resolveEntityRefsResponse = await dataHubClient.PostRequestAsync<ResolveEntityReferencesRequest, ResolveEntityReferencesResponse>(new ResolveEntityReferencesRequest()
        {
            EntityReferences = referencedEntities
        }, cancellationToken);

        var resolvedEntityRefs = resolveEntityRefsResponse.Results;

        var foundEntityRefs = referencedEntities.Join(resolvedEntityRefs, a => a.EntityId, b => b.SourceEntityReference.EntityId, (a, b) => a).ToList();
        var missingEntityRefs = referencedEntities.Except(foundEntityRefs).ToList();

        if (missingEntityRefs.Any())
        {
            var typeGroups = missingEntityRefs.GroupBy(g => new { g!.DataSource, g!.SourceEntityType, g!.EntityType });

            foreach (var typeGroup in typeGroups)
            {
                if (typeGroup.Key.DataSource?.ToLower() != config.Value.DataSource?.ToLower()) continue;

                var srcEntityIds = missingEntityRefs.Where(w => w.SourceEntityType == typeGroup.Key.SourceEntityType).Select(s => s.EntityId).ToList();
                if (request.DependencyTree.Select(s => s.EntityId).Intersect(srcEntityIds).Any()) continue;

                try
                {
                    var entityRefSrcEntityType = typeof(TSrcEntityAssemblyMarker).Assembly.GetType($"{typeof(TSrcEntityAssemblyMarker).Namespace}.{typeGroup.Key.SourceEntityType}".ToLower(), true, true);
                    var entityRefDataHubType = typeof(TDataHubAssemblyMarker).Assembly.GetExportedTypes().FirstOrDefault(w => w.Name == typeGroup.Key.EntityType && typeof(DataHubEntity).IsAssignableFrom(w));
                    var dependencyTree = request.DependencyTree.Concat(missingEntityRefs).ToList();

                    var mergeEntitiesRequestType = typeof(MergeEntitiesRequest<,>);
                    var mergeEntitiesRequestTypeGeneric = mergeEntitiesRequestType.MakeGenericType(entityRefSrcEntityType!, entityRefDataHubType!);

                    var entities = await request.GetSpecificEntitiesFunc!(entityRefSrcEntityType!, srcEntityIds);
                    
                    dynamic mergeEntitiesRequest = Activator.CreateInstance(mergeEntitiesRequestTypeGeneric, entities, dependencyTree, request.CorrelationId, request.IdFunc, request.GetSpecificEntitiesFunc)!;

                    var response = (ProcessEntityMergeResponse)((await mediator.SendAsync((IRequest)mergeEntitiesRequest, cancellationToken)) switch { { IsT1: true } result => throw result.AsT1, { AsT0: var mediatorResultValue } => mediatorResultValue });

                    var results = (List<MergeEntityResult>)response.Results;
                    var successes = results.Where(w => w.MergeOutcome != MergeOutcomes.MergeFailed).ToList();
                    var failures = results.Except(successes);

                    resolvedEntityRefs.AddRange(successes.Select(s => new ResolvedEntityReference()
                    {
                        DataHubEntityReference = new EntityReference()
                        {
                            EntityId = s.DataHubEntityId,
                            EntityType = s.DataHubEntityType
                        },
                        SourceEntityReference = new ExternalEntityReference()
                        {
                            DataSource = s.DataSource,
                            SourceEntityType = s.SourceEntityType,
                            EntityType = s.SourceEntityType,
                            EntityId = s.SourceEntityId,
                        }
                    }));
                }
                catch (Exception)
                {
                    if (!request.DependencyTree.Any())
                    {
                        //Ignore as we do not have a circular dependency
                    }
                    else
                        throw;
                }
            }
        }


        return new MergeReferencedEntitiesResponse()
        {
            ResolvedEntityReferences = resolvedEntityRefs
        };
    }
}
