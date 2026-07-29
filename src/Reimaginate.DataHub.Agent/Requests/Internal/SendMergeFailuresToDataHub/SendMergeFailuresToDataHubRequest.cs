using Reimaginate.DataHub.SharedModels.Core;
using Reimaginate.Mediator;

namespace Reimaginate.DataHub.Agent.Requests.Internal.SendMergeFailuresToDataHub;

public class SendMergeFailuresToDataHubRequest(List<MergeEntityResult> failures) : IRequest<NullResponse>
{
    public List<MergeEntityResult> Failures { get; set; } = failures;
}