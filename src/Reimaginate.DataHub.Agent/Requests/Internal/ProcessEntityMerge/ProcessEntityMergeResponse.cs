using Reimaginate.DataHub.SharedModels.Core;

namespace Reimaginate.DataHub.Agent.Requests.Internal.ProcessEntityMerge;

public class ProcessEntityMergeResponse
{
    public List<MergeEntityResult> Results { get; set; } = new();
}