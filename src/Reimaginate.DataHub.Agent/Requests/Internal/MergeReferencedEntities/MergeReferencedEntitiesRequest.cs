using System.Collections;
using Reimaginate.DataHub.SharedModels.Core;
using Reimaginate.Mediator;

// ReSharper disable IdentifierTypo

namespace Reimaginate.DataHub.Agent.Requests.Internal.MergeReferencedEntities;

public class MergeReferencedEntitiesRequest<TSrcEntityAssemblyMarker, TDataHubAssemblyMarker> : IRequest<MergeReferencedEntitiesResponse> where TSrcEntityAssemblyMarker : DataSourceEntity where TDataHubAssemblyMarker : DataHubEntity
{
    public List<ExternalEntityReference> ReferencedEntities { get; set; } = new();

    public List<ExternalEntityReference> DependencyTree { get; set; } = new();

    public string CorrelationId { get; set; }

    public Func<Type, List<string>, Task<IList>> GetSpecificEntitiesFunc { get; set; }

    public Func<object, string> IdFunc { get; set; }
}