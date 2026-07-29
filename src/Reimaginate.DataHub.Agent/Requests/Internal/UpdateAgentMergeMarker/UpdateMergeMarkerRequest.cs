using Reimaginate.DataHub.SharedModels.Markers;
using Reimaginate.Mediator;

namespace Reimaginate.DataHub.Agent.Requests.Internal.UpdateAgentMergeMarker;

public class UpdateMergeMarkerRequest : IRequest<UpdateMergeMarkerResponse>
{
    public MergeMarker Marker { get; set; }
    public string NewValue { get; set; }
}