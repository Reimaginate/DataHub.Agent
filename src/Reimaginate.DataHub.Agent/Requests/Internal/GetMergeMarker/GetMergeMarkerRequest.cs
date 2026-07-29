using Reimaginate.DataHub.SharedModels.Core;
using Reimaginate.Mediator;

namespace Reimaginate.DataHub.Agent.Requests.Internal.GetMergeMarker;

public class GetMergeMarkerRequest : IRequest<GetMergeMarkerResponse>
{
    public string SourceEntityType { get; set; }
    public string DefaultValue { get; set; }
}

public class GetMergeMarkerRequest<TEntity> : IRequest<GetMergeMarkerResponse> where TEntity : DataSourceEntity
{
    public string DefaultValue { get; set; }
}