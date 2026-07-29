using Reimaginate.DataHub.SharedModels.Core;
using Reimaginate.Mediator;

namespace Reimaginate.DataHub.Agent.Requests.Internal.SendMergeSuccessesToDataHub;

public class SendMergeSuccessesToDataHubRequest(List<MergeEntityResult> successes) : IRequest<NullResponse>
{
    public List<MergeEntityResult> Successes { get; set; } = successes;
}