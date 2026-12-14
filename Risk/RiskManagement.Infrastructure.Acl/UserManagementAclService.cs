using RestSharp;
using System.Text.Json;

namespace RiskManagement.Infrastructure.Acl;

public sealed class UserManagementAclService(HttpClient client, string clientId) : IUserManagement, IOrganizationDirectory, IDisposable
{
    private readonly RestClient rest = new(client, disposeHttpClient: true);
    private readonly Dictionary<(Guid, Guid), Task<IdentityRow[]>> identities = [];
    private readonly Dictionary<IdentityRow, Task<HashSet<string>>> permissions = [];
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private async Task<T> ExecuteRequestAsync<T>(RestRequest request, CancellationToken ct)
    {
        var response = await rest.ExecuteAsync(request, ct);
        if (!response.IsSuccessful || response.Content is null)
            throw new HttpRequestException("UserManagement request failed", response.ErrorException, response.StatusCode);
        return JsonSerializer.Deserialize<T>(response.Content, Json) ?? throw new HttpRequestException("Empty response");
    }

    public Task<PositionUnitHelper[]> GetPositionsAsync(CancellationToken ct) =>
        ExecuteRequestAsync<PositionUnitHelper[]>(new RestRequest("api/UserManagementAcl/GetPositions"), ct);

    public Task<UserViewHelper[]> GetUsersByGuidsAsync(IEnumerable<Guid> ids, CancellationToken ct) =>
        Lookup<UserViewHelper>("GetUsersBy", ids, x => x.Guid, ct);

    public Task<PositionHelper[]> GetPositionsByGuidsAsync(IEnumerable<Guid> ids, CancellationToken ct) =>
        Lookup<PositionHelper>("GetPositionsBy", ids, x => x.Guid, ct);

    private async Task<T[]> Lookup<T>(string action, IEnumerable<Guid> ids, Func<T, Guid> key, CancellationToken ct)
    {
        var requested = ids.Where(id => id != Guid.Empty).ToHashSet();
        if (requested.Count == 0) return [];
        var rows = await ExecuteRequestAsync<T[]>(new RestRequest("api/UserManagementAcl/" + action, Method.Post)
            .AddJsonBody(requested.ToArray()), ct);
        return rows.Where(x => requested.Contains(key(x))).ToArray();
    }

    public Task<UnitView[]> Units(CancellationToken ct) =>
        ExecuteRequestAsync<UnitView[]>(new RestRequest("api/UserManagementAcl/GetUnits"), ct);

    public Task<IdentityRow[]> Positions(Guid user, Guid active, CancellationToken ct)
    {
        if (!identities.TryGetValue((user,active), out var task))
            identities[(user,active)] = task = ExecuteRequestAsync<IdentityRow[]>(
                new RestRequest("api/Delegation/GetActiveDelegationsForDelegatee", Method.Post)
                    .AddJsonBody(new { UserGuid = user, PositionGuid = active }), ct);
        return task;
    }

    public async Task<bool> Allows(IdentityRow row, string permission, CancellationToken ct)
    {
        if (!permissions.TryGetValue(row, out var task))
            permissions[row] = task = LoadPermissions(row,ct);
        return (await task).Contains(permission);
    }

    private async Task<HashSet<string>> LoadPermissions(IdentityRow row, CancellationToken ct)
    {
        var request = row.IsDelegate
            ? new RestRequest("api/Delegation/GetDelegationPermissions", Method.Post).AddJsonBody(new { DelegationId = row.Id, clientId })
            : new RestRequest("api/Permission/GetPositionPermissions", Method.Post).AddJsonBody(new { row.PositionGuid, clientId });
        var csv = await ExecuteRequestAsync<string>(request,ct);
        return csv.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    public void Dispose() => rest.Dispose();
}
