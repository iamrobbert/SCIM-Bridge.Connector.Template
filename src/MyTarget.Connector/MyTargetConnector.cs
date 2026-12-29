using ScimBridge;

namespace MyTarget.Connector;

/// <summary>
/// Maps SCIM users and groups onto MyTarget. The SCIM Bridge core does all SCIM work (auth, filters,
/// PATCH, paging, errors); this class only translates resources. Rules:
/// <list type="bullet">
/// <item>Return the target's own id as the SCIM id, so no mapping table is needed.</item>
/// <item>Keep no state: several replicas serve the same target.</item>
/// <item>Be idempotent: Entra retries. Deleting what's gone, adding an existing member or removing a missing one must succeed.</item>
/// <item>Every method gets a <see cref="ScimRequestContext"/>: pass <c>context.CancellationToken</c> to every call to MyTarget,
/// log with <c>context.Logger</c> (each line carries the correlation id), and send <c>context.CorrelationId</c> on to
/// MyTarget if its API accepts a request id.</item>
/// </list>
/// The attribute mapping is fixed in code: decide which SCIM attribute goes to which MyTarget field, and write it
/// down in the README's mapping table. Admins choose what Entra puts in each SCIM attribute (for example UPN or
/// mail in userName) in Entra's own attribute mappings, so the bridge needs no mapping configuration.
/// Delete IGroupConnector if the target has no groups; the bridge then serves no /Groups.
/// Run the conformance tests in MyTarget.Connector.Tests against a test instance to check your work.
/// </summary>
public sealed class MyTargetConnector(MyTargetClient client) : IUserConnector, IGroupConnector, IScimSchemaSource
{
    /// <summary>The target's API. Use it in the methods below.</summary>
    internal MyTargetClient Client { get; } = client;

    /// <summary>
    /// What /Schemas and /ResourceTypes advertise: list the attributes your mapping stores, matching the README.
    /// Delete this property (and IScimSchemaSource) to advertise the full RFC 7643 schemas instead, including the
    /// enterprise extension. Either way the core accepts every attribute Entra sends; this is discovery, not validation.
    /// </summary>
    public ScimConnectorSchema Schema { get; } = ScimConnectorSchema.Default with
    {
        User = new ScimResourceSchema(
            ScimStandardSchemas.User.Only("userName", "name.givenName", "name.familyName", "displayName", "active", "emails", "externalId"),
            ScimStandardSchemas.EnterpriseUser.Only("department")),
    };

    // ---------- Users ----------

    public Task<ScimUser?> GetUserAsync(string id, ScimRequestContext context)
    {
        // Fetch the user by the target's id. Return null when it doesn't exist.
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<ScimUser>> QueryUsersAsync(ResourceQuery query, ScimRequestContext context)
    {
        // Entra always asks with userName eq "x" first. Look that up directly if the target can:
        //   if (query.Filter.TryGetRequiredEquality("userName", out var userName)) { ... }
        // Otherwise return all users; the core applies the exact filter and pages.
        throw new NotImplementedException();
    }

    public Task<ScimUser> CreateUserAsync(ScimUser user, ScimRequestContext context)
    {
        // Create the user and return it with the target's id. If the userName already exists,
        // throw ScimException.Uniqueness(...) so Entra matches and updates instead.
        throw new NotImplementedException();
    }

    public Task<ScimUser> UpdateUserAsync(string id, ScimUser current, ScimUser desired, ScimRequestContext context)
    {
        // Send only what differs between current and desired. desired.Active == false means disable.
        throw new NotImplementedException();
    }

    public Task DeleteUserAsync(string id, ScimRequestContext context)
    {
        // Delete the user. A user that's already gone is success.
        throw new NotImplementedException();
    }

    // ---------- Groups ----------

    public Task<ScimGroup?> GetGroupAsync(string id, bool includeMembers, ScimRequestContext context)
    {
        // Skip loading members when includeMembers is false: Entra asks that way and groups can be large.
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<ScimGroup>> QueryGroupsAsync(ResourceQuery query, ScimRequestContext context)
    {
        // Entra asks with displayName eq "x". Narrow with TryGetRequiredEquality("displayName", ...) if possible.
        throw new NotImplementedException();
    }

    public Task<ScimGroup> CreateGroupAsync(ScimGroup group, ScimRequestContext context)
    {
        // Create the group and add group.Members.
        throw new NotImplementedException();
    }

    public Task UpdateGroupAsync(string id, GroupChange change, ScimRequestContext context)
    {
        // Apply change.DisplayName (null: unchanged) and, when change.ExternalIdChanged, change.ExternalId (null clears it);
        // then change.ReplaceMembers (full list) or AddMembers / RemoveMembers (delta).
        throw new NotImplementedException();
    }

    public Task DeleteGroupAsync(string id, ScimRequestContext context)
    {
        // Delete the group. A group that's already gone is success.
        throw new NotImplementedException();
    }
}
