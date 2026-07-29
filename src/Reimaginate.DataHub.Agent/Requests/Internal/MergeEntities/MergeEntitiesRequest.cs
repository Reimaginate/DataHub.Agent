using System.Collections;
using Reimaginate.DataHub.Agent.Requests.Internal.ProcessEntityMerge;
using Reimaginate.DataHub.SharedModels.Core;
using Reimaginate.Mediator;

namespace Reimaginate.DataHub.Agent.Requests.Internal.MergeEntities;

public class MergeEntitiesRequest<TSrcEntity, TDataHubEntity> : IRequest<ProcessEntityMergeResponse> where TSrcEntity : DataSourceEntity where TDataHubEntity : DataHubEntity
{
    public MergeEntitiesRequest()
    {

    }

    public MergeEntitiesRequest(List<TSrcEntity> entities, List<ExternalEntityReference> dependencyTree, string correlationId, Func<object, string> idFunc, Func<Type, List<string>, Task<IList>> getSpecificEntitiesFunc) : this()
    {
        Entities = entities;
        DependencyTree = dependencyTree;
        CorrelationId = correlationId;
        IdFunc = idFunc;
        GetSpecificEntitiesFunc = getSpecificEntitiesFunc;
    }

    public List<TSrcEntity> Entities { get; set; }

    public List<ExternalEntityReference> DependencyTree { get; set; } = new();

    public Func<Type, List<string>, Task<IList>> GetSpecificEntitiesFunc { get; set; }

    public Func<object, string> IdFunc { get; set; }

    public string CorrelationId { get; set; }

    public string SourceEntityTypeOverride { get; set; }

    public string DataSourceOverride { get; set; }

    public DateTimeOffset? LastUpdated { get; set; }

    public Dictionary<string, object> Cache { get; set; }
}
