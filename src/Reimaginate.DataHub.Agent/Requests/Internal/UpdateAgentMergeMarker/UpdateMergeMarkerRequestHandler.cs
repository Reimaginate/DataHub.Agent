using Reimaginate.Mediator;

namespace Reimaginate.DataHub.Agent.Requests.Internal.UpdateAgentMergeMarker;

public class UpdateMergeMarkerRequestHandler(IDataHubClient dataHubClient) : IHandler<UpdateMergeMarkerRequest, UpdateMergeMarkerResponse>
{
    public async Task<UpdateMergeMarkerResponse> HandleAsync(UpdateMergeMarkerRequest request, CancellationToken cancellationToken)
    {
        var updateMergeMarkerRequest = new SharedModels.Requests.Client.UpdateMergeMarkerRequest()
        {
            MergeMarker = request.Marker,
            NewValue = request.NewValue
        };

        var response = await dataHubClient.PostRequestAsync<SharedModels.Requests.Client.UpdateMergeMarkerRequest, SharedModels.Requests.Client.UpdateMergeMarkerResponse>(updateMergeMarkerRequest, cancellationToken);

        return new UpdateMergeMarkerResponse()
        {
            ResultingMergeMarker = response.ResultingMergeMarker
        };
    }
}