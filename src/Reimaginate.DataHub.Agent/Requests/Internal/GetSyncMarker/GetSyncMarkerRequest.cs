using Reimaginate.DataHub.SharedModels.Core;
using Reimaginate.Mediator;

namespace Reimaginate.DataHub.Agent.Requests.Internal.GetSyncMarker;

public class GetSyncMarkerRequest<TEntity> : IRequest<GetSyncMarkerResponse<TEntity>> where TEntity : DataSourceEntity
{
    public string DefaultValue { get; set; }
}