using RiskManagement;
using RiskManagement.Infrastructure.Acl;
using System.Net.Http.Json;
using System.Net;

internal sealed class DirectoryChecks : HttpMessageHandler
{
    private readonly Guid id = Guid.NewGuid();
    private int calls;
    internal static async Task Run()
    {
        var handler = new DirectoryChecks();
        using var client = new HttpClient(handler) {BaseAddress = new Uri("https://example.invalid/")};
        client.DefaultRequestHeaders.Authorization = new("Bearer","test");
        using var service = new UserManagementAclService(client, "RiskManage");
        if ((await service.GetUsersByGuidsAsync([Guid.Empty],default)).Length != 0 || handler.calls != 0)
            throw new Exception("Empty directory lookup");
        var users = await service.GetUsersByGuidsAsync([handler.id,handler.id],default);
        var positions = await service.GetPositionsByGuidsAsync([handler.id],default);
        if (users.Single().Guid != handler.id || positions.Single().Guid != handler.id || handler.calls != 2)
            throw new Exception("Directory results outside request");
        Console.WriteLine("UserManagement directory contract verified with simulated HTTP.");
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct)
    {
        calls++;
        if (request.Method != HttpMethod.Post || request.Headers.Authorization?.Parameter != "test" ||
            (await request.Content!.ReadFromJsonAsync<Guid[]>(ct))!.Single() != id)
            throw new Exception("Unexpected directory request");
        var content = request.RequestUri!.AbsolutePath switch
        {
            "/api/UserManagementAcl/GetUsersBy" => JsonContent.Create(new[]{new UserViewHelper(id,"test","test",Guid.NewGuid())}),
            "/api/UserManagementAcl/GetPositionsBy" => JsonContent.Create(new[]{new PositionHelper(id,"test"),new PositionHelper(Guid.NewGuid(),"unrequested")}),
            _ => throw new Exception("Incorrect directory endpoint")
        };
        return new HttpResponseMessage(HttpStatusCode.OK){ Content=content };
    }
}
