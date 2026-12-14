using System.Net.Http.Json;
using System.Text.Json;
using RiskManagement;
using RiskManagement.Domain.Shared.Notifications;

internal sealed class TestOrganization(Guid other) : IOrganizationDirectory
{
    public Task<PositionUnitHelper[]> GetPositionsAsync(CancellationToken ct) =>
        Task.FromResult<PositionUnitHelper[]>([new(other, "دوم", null, null)]);
    public Task<UserViewHelper[]> GetUsersByGuidsAsync(IEnumerable<Guid> ids, CancellationToken ct) =>
        Task.FromResult(Array.Empty<UserViewHelper>());
    public Task<PositionHelper[]> GetPositionsByGuidsAsync(IEnumerable<Guid> ids, CancellationToken ct) =>
        Task.FromResult<PositionHelper[]>(ids.Contains(other) ? [new(other, "دوم")] : []);
}
internal sealed class TestBroadcast : IRealtimeBroadcaster
{
    public static Guid Recipient;
    public Task BroadcastAsync(IReadOnlyCollection<RealtimeMessage> messages, CancellationToken ct = default)
    {
        Recipient = messages.Single().PositionGuids.Single();
        return Task.CompletedTask;
    }
}
internal static class RouteChecks
{
    public static async Task Run(HttpClient client, Guid unit, Guid own, Guid other)
    {
        async Task<JsonElement> Call(string route, object? command = null)
        {
            var response = command == null ? await client.GetAsync("/api/" + route)
                : await client.PostAsJsonAsync("/api/" + route, command);
            var body = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) throw new Exception(route + " " + body);
            var result = JsonSerializer.Deserialize<JsonElement>(body);
            if (!result.GetProperty("isSuccess").GetBoolean()) throw new Exception(route + " " + body);
            return result.GetProperty("data");
        }
        if ((await client.GetAsync("/api/Impact/GetList?q=%3CSCRIPT")).StatusCode != System.Net.HttpStatusCode.BadRequest)
            throw new Exception("AntiXss middleware");
        if ((await Call("RiskAccess/OrganizationPositions"))[0].GetProperty("guid").GetGuid() != other)
            throw new Exception("Organization recipient lookup");
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "SchemaTables.csv"))
            .Skip(1).Select(l => l.Split(',')).Where(a => a[4] == "position").Select(a => a[2]).ToList();
        string[] first = ["RiskAssessmentForm","RiskHeader","RiskRecord","Venture","RiskStrategy","StrategyImpactItem",
            "RiskIdentification","RiskDetail","ControlHeader","JobHazard","EnvironmentalAssessment","VentureResponsibility","Approach","RiskSeverity"];
        await Call("Probability/Create", new { title="P", abbreviation="P" });
        var probability = (await Call("Probability/GetForCombo"))[0].GetProperty("id").GetInt32();
        var consequence = (await Call("Consequence/GetForCombo"))[0].GetProperty("id").GetInt32();
        var keys = new Dictionary<string,Guid>();
        foreach (var name in first.Concat(rows.Except(first)).Where(x => x != "RiskAnalysisLog"))
        {
            var fields = new Dictionary<string,object>();
            var dto = typeof(RiskManagement.Application.Contracts.Probability.CreateProbabilityDto).Assembly
                .GetType($"RiskManagement.Application.Contracts.{name}.Create{name}Dto",true)!;
            foreach (var p in dto.GetProperties())
            {
                var t = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;
                if (t == typeof(string)) fields[p.Name] = "A";
                else if (t == typeof(Guid)) fields[p.Name] = p.Name == "UnitGuid" || p.Name == "LeadUnitGuid" ? unit : other;
                else if (t == typeof(bool)) fields[p.Name] = false;
                else if (p.GetCustomAttributes(typeof(System.ComponentModel.DataAnnotations.RequiredAttribute), true).Length > 0 ||
                    !p.Name.EndsWith("RelatedId") && !p.Name.EndsWith("Id")) fields[p.Name] = 1;
            }
            if (name == "RiskGrade") { fields["ProbabilityId"]=probability; fields["ConsequenceId"]=consequence; }
            if (name == "EnvironmentalTemplateActivity") fields["UnitGuid"] = unit;
            var guid = (await Call(name+"/Create",fields)).GetGuid();
            if (name is "ControlDetail" or "RiskHeader" or "ControlHeader" or "Approach" or "RiskSeverity" or
                "EnvironmentalActivity" or "EnvironmentalEffect" or "EnvironmentalAspect" or "RiskGrade")
            {
                var duplicate = await client.PostAsJsonAsync("/api/"+name+"/Create", fields);
                if ((await duplicate.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("isSuccess").GetBoolean())
                    throw new Exception("Duplicate accepted "+name);
            }
            keys[name] = guid;
            var row = await Call(name+"/GetForEdit/"+guid);
            if (row.GetProperty("revision").GetInt64()!=1 ||
                (await Call(name+"/GetList")).GetArrayLength()==0 ||
                (await Call(name+"/GetForCombo")).GetArrayLength()==0) throw new Exception(name);
            if (name is "Workflow" or "VentureResponsibility") continue;
            fields["Guid"] = guid;
            fields["Revision"] = 1;
            await Call(name+"/Edit",fields);
            if ((await Call(name+"/GetForEdit/"+guid)).GetProperty("revision").GetInt64()!=2)
                throw new Exception("Revision "+name);
        }
        if ((await Call("RiskGrade/GetMatrix")).GetArrayLength()!=1) throw new Exception("Matrix");
        var read = "Workflow/MarkRead/" + keys["Workflow"] + "?revision=1";
        var denied = await client.PostAsJsonAsync("/api/"+read,new{});
        if ((await denied.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("isSuccess").GetBoolean()) throw new Exception("Sender acknowledged");
        var log = (await Call("RiskAnalysisLog/GetList"))[0];
        await Call("RiskAnalysisLog/GetForEdit/" + log.GetProperty("guid").GetGuid());
        await Call("RiskAnalysisLog/GetForCombo");
        client.DefaultRequestHeaders.Remove("X-Position-Guid");
        client.DefaultRequestHeaders.Add("X-Position-Guid",other.ToString());
        if (TestBroadcast.Recipient != other || (await Call("Workflow/GetList")).GetArrayLength()!=1)
            throw new Exception("Inbox");
        await Call(read, new{});
        if (!(await Call("Workflow/GetList"))[0].GetProperty("isRead").GetBoolean() || (await Call("RiskGrade/GetMatrix")).GetArrayLength()!=0) throw new Exception("Recipient scope");
        foreach (var name in rows.Where(x => x != "Workflow"))
            if ((await Call(name+"/GetList")).GetArrayLength()!=0) throw new Exception("Position leak "+name);
        client.DefaultRequestHeaders.Remove("X-Position-Guid");
        client.DefaultRequestHeaders.Add("X-Position-Guid",own.ToString());
        foreach (var (name,key) in keys.Reverse())
        {
            if (name is "RiskAnalysis" or "RiskRecord" or "Workflow") continue;
            var revision = name == "VentureResponsibility" ? 1 : 2;
            await Call(name+"/Delete/"+key+"?revision="+revision,new{});
        }
        Console.WriteLine($"Verified {rows.Count} additional controllers across positions");
    }
}
