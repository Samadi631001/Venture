using System.Net.Http.Json;
using System.Text.Json;
using RiskManagement;
using RiskManagement.Domain.Shared.Notifications;

internal sealed class TestOrganization(Guid other,Guid own,Guid unit) : IOrganizationDirectory
{
    public Task<PositionUnitHelper[]> GetPositionsAsync(CancellationToken ct) =>
        Task.FromResult<PositionUnitHelper[]>([new(other, "دوم", unit, "اداره"),new(own, "اول", unit, "اداره")]);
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
            if (name == "VentureControl") fields["VentureId"]=1;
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
        void Act(Guid position)
        {
            client.DefaultRequestHeaders.Remove("X-Position-Guid");
            client.DefaultRequestHeaders.Add("X-Position-Guid",position.ToString());
        }
        async Task<(Guid guid,int id)> Create(string name,object dto)
        {
            var guid=(await Call(name+"/Create",dto)).GetGuid();
            return (guid,(await Call(name+"/GetForEdit/"+guid)).GetProperty("id").GetInt32());
        }
        async Task Move(string kind,Guid guid,string action,Guid receiver,int target,int? periodId=null)
        {
            var status=await Call($"Workflow/Status/{kind}/{guid}");
            if(!status.GetProperty("options").EnumerateArray().Any(x=>x.GetProperty("action").GetString()==action))
                throw new Exception($"Missing {action} on {kind}: {status}");
            var flow=status.GetProperty("flow");
            var command=new {kind,guid,action,receiver,periodId,comment="بررسی",sequence=flow.GetProperty("sequence").GetInt32(),
                revision=flow.GetProperty("document").GetProperty("revision").GetInt64()};
            await Call("Workflow/Process",command);
            var replay=await client.PostAsJsonAsync("/api/Workflow/Process",command);
            if((await replay.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("isSuccess").GetBoolean())
                throw new Exception("Stale transition accepted");
            Act(receiver);
            var next=await Call($"Workflow/Status/{kind}/{guid}");
            if(next.GetProperty("flow").GetProperty("stage").GetInt32()!=target ||
                next.GetProperty("flow").GetProperty("history").GetArrayLength()!=command.sequence+1)
                throw new Exception("Wrong stage "+kind);
        }
        var risk=await Create("RiskHeader",new{unitGuid=unit,date="1405/01/01",number=55});
        var line=await Create("RiskDetail",new{riskHeaderId=risk.id,description="عامل"});
        var control=await Create("ControlHeader",new{riskHeaderId=risk.id,riskDetailId=line.id});
        await Create("ControlDetail",new{controlHeaderId=control.id,description="اقدام"});
        foreach(var (name,id) in new[]{("RiskHeader",risk.guid),("ControlHeader",control.guid)})
        {
            var status=await client.GetFromJsonAsync<JsonElement>($"/api/Workflow/Status/{name}/{id}");
            var request=await client.PostAsJsonAsync("/api/Workflow/Process",new{kind=name,guid=id,sequence=0,revision=1,action="send",receiver=other});
            if(status.GetProperty("isSuccess").GetBoolean() ||
                (await request.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("isSuccess").GetBoolean())
                throw new Exception("Unexpected workflow for "+name);
            if ((await Call(name+"/GetList"))[0].TryGetProperty("stage",out _))
                throw new Exception("Unexpected workflow stage for "+name);
        }
        await Create("RiskDetail",new{riskHeaderId=risk.id,description="عامل دیگر"});
        var env=await Create("EnvironmentalAssessment",new{unitGuid=unit,formNumber="21",processType=1});
        if((await Call("Workflow/Status/EnvironmentalAssessment/"+env.guid)).GetProperty("options").GetArrayLength()!=0)
            throw new Exception("Empty document is actionable");
        Act(other);
        var hidden=await client.GetFromJsonAsync<JsonElement>("/api/Workflow/Status/EnvironmentalAssessment/"+env.guid);
        if(hidden.GetProperty("isSuccess").GetBoolean()) throw new Exception("Draft disclosed");
        Act(own);
        var detail=await Create("EnvironmentalAssessmentDetail",new{environmentalAssessmentId=env.id,coefficientId=1});
        await Create("VentureControl",new{environmentalAssessmentDetailId=detail.id,description="کنترل"});
        await Move("EnvironmentalAssessment",env.guid,"send",other,3);
        {
            var pending=await Call("Workflow/GetList");
            if(!pending.EnumerateArray().Any(x=>x.GetProperty("isPending").GetBoolean() &&
                x.GetProperty("documentGuid").GetGuid()==env.guid)) throw new Exception("Missing pending document");
            var noReason=await client.PostAsJsonAsync("/api/Workflow/Process",new{kind="EnvironmentalAssessment",guid=env.guid,sequence=1,revision=2,action="return"});
            if((await noReason.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("isSuccess").GetBoolean())
                throw new Exception("Return without reason accepted");
        }
        await Move("EnvironmentalAssessment",env.guid,"send",own,12);
        await Move("EnvironmentalAssessment",env.guid,"return",own,1);
        await Move("EnvironmentalAssessment",env.guid,"send",other,3);
        await Move("EnvironmentalAssessment",env.guid,"send",own,12);
        await Move("EnvironmentalAssessment",env.guid,"archive",own,4);
        var locked=await client.PostAsJsonAsync("/api/EnvironmentalAssessmentDetail/Create",new{environmentalAssessmentId=env.id,coefficientId=1});
        if((int)locked.StatusCode!=RiskManagement.Presentation.Api.ExceptionMiddlewareExtension.UserControlledErrorCode ||
           !(await locked.Content.ReadAsStringAsync()).Contains("مرحله ثبت"))
            throw new Exception("Archived child change accepted");
        var job=await Create("JobHazard",new{unitGuid=unit,title="مخاطره"});
        var period=await Create("JobHazardPeriod",new{periodDescription="دوره جدید"});
        await Create("JobHazardAnalysis",new{jobHazardId=job.id});
        await Create("VentureControl",new{jobHazardId=job.id,description="کنترل"});
        await Move("JobHazard",job.guid,"send",other,3);
        await Move("JobHazard",job.guid,"send",own,13);
        await Move("JobHazard",job.guid,"monitor",own,1,period.id);
        if((await Call("JobHazard/GetForEdit/"+job.guid)).GetProperty("jobHazardPeriodId").GetInt32()!=period.id)
            throw new Exception("Missing monitoring period");
        await Move("JobHazard",job.guid,"send",other,3);
        await Move("JobHazard",job.guid,"send",own,13);
        await Move("JobHazard",job.guid,"archive",own,4);
        var newPeriod=await Create("VenturePeriod",new{periodDescription="دوره ریسک"});
        var venture=await Create("Venture",new{unitGuid=unit,description="ریسک"});
        await Create("VentureAnalysis",new{ventureId=venture.id});
        await Create("VentureControl",new{ventureId=venture.id,description="کنترل"});
        await Move("Venture",venture.guid,"send",other,5);
        await Move("Venture",venture.guid,"send",own,3);
        await Move("Venture",venture.guid,"send",other,6);
        await Move("Venture",venture.guid,"committee",own,7);
        await Move("Venture",venture.guid,"return",other,6);
        await Create("VenturePeriod",new{periodDescription="دوره سمت گیرنده"});
        var visiblePeriods=(await Call("Workflow/Status/Venture/"+venture.guid)).GetProperty("flow")
            .GetProperty("document").GetProperty("periods");
        if (visiblePeriods.GetArrayLength()!=1 || visiblePeriods[0].GetProperty("id").GetInt32()!=newPeriod.id)
            throw new Exception("Monitoring period scope");
        await Move("Venture",venture.guid,"monitor",other,5,newPeriod.id);
        await Move("Venture",venture.guid,"send",own,3);
        await Move("Venture",venture.guid,"send",other,6);
        await Move("Venture",venture.guid,"send",own,9);

        await Move("Venture",venture.guid,"archive",own,4);
        Console.WriteLine("Three workflows verified, RiskHeader and ControlHeader excluded");
    }
}
