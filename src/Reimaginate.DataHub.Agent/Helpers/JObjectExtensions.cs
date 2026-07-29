using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Reimaginate.DataHub.SharedModels.Core;

namespace Reimaginate.DataHub.Agent.Helpers;

public static class JObjectExtensions
{
    public static T ToObjectIgnoreErrors<T>(this JObject jObject)
    {
        var ser = new JsonSerializer();
        ser.Error += (_, args) =>
        {
            if (args.ErrorContext.Error.Message.StartsWith("Error reading"))
            {
                args.ErrorContext.Handled = true;
            }
        };

        return jObject.ToObject<T>(ser);
    }

    public static IEnumerable<JObject> ExtractExternalEntityReferenceTokens(this JObject source)
    {
        return source.Descendants()
            .OfType<JObject>()
            .Where(w => w.ContainsKey("@Tag") && w.Value<string>("@Tag") == nameof(ExternalEntityReference));
    }
    public static IEnumerable<ExternalEntityReference> ExtractExternalEntityReferences(this JObject source)
    {
        return source.Descendants()
            .OfType<JObject>()
            .Where(w => w.ContainsKey("@Tag") && w.Value<string>("@Tag") == nameof(ExternalEntityReference))
            .Select(entityRef => entityRef.ToObjectIgnoreErrors<ExternalEntityReference>())
            .DistinctBy(d => $"{d.DataSource}_{d.EntityType}_{d.SourceEntityType}_{d.EntityId}");
    }
}