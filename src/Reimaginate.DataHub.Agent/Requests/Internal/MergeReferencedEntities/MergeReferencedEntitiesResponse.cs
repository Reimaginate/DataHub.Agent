using Reimaginate.DataHub.SharedModels.Core;

namespace Reimaginate.DataHub.Agent.Requests.Internal.MergeReferencedEntities;

public class MergeReferencedEntitiesResponse
{
    public List<ResolvedEntityReference> ResolvedEntityReferences { get; set; }
}