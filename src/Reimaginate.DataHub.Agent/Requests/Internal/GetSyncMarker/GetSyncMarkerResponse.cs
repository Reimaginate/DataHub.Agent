using Reimaginate.DataHub.SharedModels.Core;
using Reimaginate.DataHub.SharedModels.Markers;

namespace Reimaginate.DataHub.Agent.Requests.Internal.GetSyncMarker;

public class GetSyncMarkerResponse<TEntity> where TEntity : DataSourceEntity
{
    public SyncMarker SyncMarker { get; set; }
}