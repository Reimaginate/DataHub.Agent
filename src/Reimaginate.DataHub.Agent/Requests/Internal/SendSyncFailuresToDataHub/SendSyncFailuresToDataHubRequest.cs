using Reimaginate.DataHub.SharedModels.Core;
using Reimaginate.Mediator;

namespace Reimaginate.DataHub.Agent.Requests.Internal.SendSyncFailuresToDataHub;

public class SendSyncFailuresToDataHubRequest(List<SyncEntityResult> failures) : IRequest<NullResponse>
{
    public List<SyncEntityResult> Failures { get; set; } = failures;
}