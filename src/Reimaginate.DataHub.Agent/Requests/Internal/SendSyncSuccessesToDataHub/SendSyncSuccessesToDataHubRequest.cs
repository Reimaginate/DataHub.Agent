using Reimaginate.DataHub.SharedModels.Core;
using Reimaginate.Mediator;

namespace Reimaginate.DataHub.Agent.Requests.Internal.SendSyncSuccessesToDataHub;

public class SendSyncSuccessesToDataHubRequest(List<SyncEntityResult> successes) : IRequest<NullResponse>
{
    public List<SyncEntityResult> Successes { get; set; } = successes;
}