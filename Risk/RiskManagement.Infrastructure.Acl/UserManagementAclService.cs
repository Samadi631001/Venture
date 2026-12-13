using System.Net.Http.Json;
namespace RiskManagement;
public sealed class UserManagementAclService(HttpClient client, string clientId) : IUserManagement
{
    public async Task<UnitView[]> Units(CancellationToken ct) =>
        await client.GetFromJsonAsync<UnitView[]>("api/UserManagementAcl/GetUnits",ct)
        ?? throw new HttpRequestException("Empty unit list");

    async Task<T> Post<T>(string path, object body, CancellationToken ct)
    {
        using var result = await client.PostAsJsonAsync("api/" + path, body, ct);
        result.EnsureSuccessStatusCode();
        return await result.Content.ReadFromJsonAsync<T>(cancellationToken: ct)
            ?? throw new HttpRequestException("Empty UserManagement response");
    }
    public Task<IdentityRow[]> Positions(Guid user, Guid active, CancellationToken ct) =>
        Post<IdentityRow[]>("Delegation/GetActiveDelegationsForDelegatee",
            new { UserGuid = user, PositionGuid = active }, ct);

    public async Task<bool> Allows(IdentityRow row, string permission, CancellationToken ct)
    {
        var csv = row.IsDelegate
            ? await Post<string>("Delegation/GetDelegationPermissions", new { DelegationId = row.Id, clientId }, ct)
            : await Post<string>("Permission/GetPositionPermissions", new { row.PositionGuid, clientId }, ct);
        return csv.Split(',', StringSplitOptions.TrimEntries).Contains(permission, StringComparer.OrdinalIgnoreCase);
    }
}
