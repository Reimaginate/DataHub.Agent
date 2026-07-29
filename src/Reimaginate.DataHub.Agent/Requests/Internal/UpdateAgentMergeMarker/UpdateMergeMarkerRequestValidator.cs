using FluentValidation;

namespace Reimaginate.DataHub.Agent.Requests.Internal.UpdateAgentMergeMarker;

public class UpdateMergeMarkerRequestValidator : AbstractValidator<UpdateMergeMarkerRequest>
{
    public UpdateMergeMarkerRequestValidator()
    {
        RuleFor(r => r.Marker).NotNull();
        RuleFor(r => r.Marker!.DataSource).NotEmpty();
        RuleFor(r => r.Marker!.AgentId).NotEmpty();
        RuleFor(r => r.Marker!.EntityType).NotEmpty();
        RuleFor(r => r.NewValue).NotEmpty();
    }
}