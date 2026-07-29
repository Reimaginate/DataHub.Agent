using System.Collections;
using Reimaginate.DataHub.SharedModels.Core;
using Reimaginate.Mediator;

namespace Reimaginate.DataHub.Agent.Requests.Internal.ProcessEntityMerge;

public class ProcessEntityMergeRequest<TSrcEntity, TDataHubEntity>(List<TSrcEntity> srcEntities = null, List<ExternalEntityReference> dependencyTree = null)
    : IRequest<ProcessEntityMergeResponse>
    where TSrcEntity : DataSourceEntity
    where TDataHubEntity : DataHubEntity
{
    public List<TSrcEntity> SrcEntities { get; set; } = srcEntities;

    public List<ExternalEntityReference> DependencyTree { get; set; } = dependencyTree;

    public string CorrelationId { get; set; }

    public Func<Type, List<string>, Task<IList>> GetSpecificEntitiesFunc { get; set; }
    
    public Func<object, string> IdFunc { get; set; }

    public string SourceEntityTypeOverride { get; set; }

    public string DataSourceOverride { get; set; }

    public DateTimeOffset? LastUpdated { get; set; }

    public Dictionary<string, object> Cache { get; set; }

}
