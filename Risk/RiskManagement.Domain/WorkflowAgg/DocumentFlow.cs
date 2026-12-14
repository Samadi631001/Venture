namespace RiskManagement.Domain.WorkflowAgg;

public record FlowOption(string Action, int Stage, string Title, Guid? Receiver = null);
public record FlowPeriod(int Id, string Title);
public record FlowDocument(int Id, Guid Owner, long Revision, Guid? Unit, string Title,
    string[] Details, string? Blocker, FlowPeriod[] Periods);
public record FlowEntry(int Sequence, int Stage, string Decision, Guid Sender, Guid Receiver,
    string? Date, string? Time, string? Comment, int? TargetPeriodId, int Version);
public record DocumentFlow(string Kind, Guid Guid, FlowDocument Document, FlowEntry[] History, WorkflowRoute Route, int? StartAfter)
{
    public int Stage => History.LastOrDefault()?.Stage ?? 1;
    public int Sequence => History.LastOrDefault()?.Sequence ?? 0;
    public Guid Assigned => History.LastOrDefault()?.Receiver ?? Document.Owner;

    public static bool Supported(string kind) => kind is "RiskHeader" or "ControlHeader" or
        "EnvironmentalAssessment" or "JobHazard" or "Venture";

    public string Permission => PermissionFor(Stage);
    public string PermissionFor(int stage) => stage switch
    {
        1 => Kind + ".Write",
        2 or 3 => "Workflow.Supervisor",
        5 => "Workflow.Liaison",
        6 => "Workflow.Secretary",
        7 => "Workflow.Committee",
        9 or 11 => "Workflow.Review",
        12 => "Workflow.Environment",
        13 => "Workflow.Safety",
        _ => "Workflow.Write"
    };

    public FlowOption[] Options(Guid position)
    {
        if (position != Assigned || Stage == 4) return [];
        var options = new List<FlowOption>();
        if (Stage != 1)
        {
            // Replay returns so a second return goes back through the actual path.
            var path = new List<(int Stage,Guid Position)> { (1,Document.Owner) };
            foreach (var entry in History)
            {
                if (entry.Decision=="monitor") path.RemoveRange(1,path.Count-1);
                var index=path.FindLastIndex(x=>x.Stage==entry.Stage);
                if (index>=0) path.RemoveRange(index,path.Count-index);
                path.Add((entry.Stage,entry.Receiver));
            }
            var previous = Kind is "JobHazard" or "EnvironmentalAssessment" ? path[0] : path[^2];
            options.Add(new("return",previous.Stage,"عودت برای اصلاح",previous.Position));
        }
        if (Document.Blocker != null) return options.ToArray();
        var indexInRoute=Array.IndexOf(Route.Stages,StartAfter ?? Stage);
        var next=Stage==7 ? 9 : indexInRoute<0 ? 0 : Route.Stages.ElementAtOrDefault(indexInRoute+1);
        if (next==4) options.Add(new("archive",4,"تأیید و بایگانی",Document.Owner));
        else if(next!=0)
        {
            var title=next switch
            {
                2=>"تأیید مسئول", 3=>"مسئول واحد", 5=>"رابط ریسک", 6=>"دبیر کمیته",
                9=>"خاتمه", 11=>"بازبینی", 12=>"کارشناس محیط زیست", 13=>"مسئول ایمنی",
                _=>throw new InvalidOperationException()
            };
            options.Add(new("send",next,"ارسال به "+title));
        }
        if (Kind=="Venture" && Stage==6) options.Add(new("committee",7,"طرح در کمیته عالی"));
        if (Stage is 6 or 7 or 13 && Document.Periods.Length != 0)
            options.Add(new("monitor",Kind=="Venture"?5:1,"پایش مجدد",
                Kind=="Venture"?History.LastOrDefault(h=>h.Stage==5)?.Receiver:Document.Owner));
        return options.ToArray();
    }
}

public sealed class WorkflowLockedException(string message) : InvalidOperationException(message);
