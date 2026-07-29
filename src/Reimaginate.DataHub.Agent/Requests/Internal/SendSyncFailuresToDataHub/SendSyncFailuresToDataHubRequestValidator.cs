using FluentValidation;

namespace Reimaginate.DataHub.Agent.Requests.Internal.SendSyncFailuresToDataHub;

public class SendSyncFailuresToDataHubRequestValidator : AbstractValidator<SendSyncFailuresToDataHubRequest>
{
    public SendSyncFailuresToDataHubRequestValidator()
    {
        RuleFor(r => r.Failures).NotEmpty();
    }
}