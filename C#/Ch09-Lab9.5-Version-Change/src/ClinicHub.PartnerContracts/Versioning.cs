using System.Text.Json.Nodes;

namespace ClinicHub.PartnerContracts;

/// <summary>
/// One change to the partner API's response, and how to undo it for partners pinned to an older version.
/// The API always builds the current response, then runs it back through every change newer than the partner's pin.
/// </summary>
public interface IVersionChange
{
    /// <summary>The version that introduced the change.</summary>
    DateOnly IntroducedIn { get; }

    /// <summary>Turns a response in the new shape into the shape the version before this one returned.</summary>
    JsonObject Downgrade(JsonObject response);
}

public sealed class VersionPipeline(IEnumerable<IVersionChange> changes)
{
    private readonly IVersionChange[] _newestFirst = changes.OrderByDescending(c => c.IntroducedIn).ToArray();

    public JsonObject ForPartner(JsonObject current, DateOnly pinnedVersion)
    {
        var response = current.DeepClone().AsObject();
        foreach (var change in _newestFirst.Where(c => c.IntroducedIn > pinnedVersion))
            response = change.Downgrade(response);
        return response;
    }
}
