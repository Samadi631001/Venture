namespace RiskManagement.Domain.WorkflowAgg;

// Published versions stay available for documents that have already left the draft stage.
public sealed record WorkflowRoute(int Version, string Kind, Guid? Unit, bool Active, int[] Stages);

public sealed class WorkflowRoutes
{
    private static readonly Dictionary<string,int[]> Defaults = new()
    {
        ["RiskHeader"] = [1,2,4],
        ["ControlHeader"] = [1,2,4],
        ["JobHazard"] = [1,3,13,4],
        ["EnvironmentalAssessment"] = [1,3,12,4],
        ["Venture"] = [1,5,3,6,9,4]
    };
    private readonly WorkflowRoute[] routes;

    public WorkflowRoutes(WorkflowRoute[] routes)
    {
        this.routes=routes;
        if (routes.GroupBy(x=>(x.Kind,x.Version)).Any(g=>g.Count()>1) ||
            routes.Where(x=>x.Active).GroupBy(x=>(x.Kind,x.Unit)).Any(g=>g.Count()>1))
            throw new InvalidOperationException("نسخه یا مسیر فعال تکراری است.");
        foreach (var r in routes)
        {
            if (r.Version<2 || !Defaults.TryGetValue(r.Kind,out var required) || r.Stages==null ||
                !(r.Stages.SequenceEqual(required) ||
                  r.Kind=="Venture" && r.Stages.SequenceEqual(new[]{1,5,3,6,11,9,4}) ||
                  r.Kind is "RiskHeader" or "ControlHeader" && r.Stages.SequenceEqual(new[]{1,3,4})))
                throw new InvalidOperationException("ترتیب مراحل گردش معتبر نیست.");
        }
    }

    public WorkflowRoute? Resolve(string kind,Guid? unit,int? version)
    {
        if (!Defaults.TryGetValue(kind,out var stages)) return null;
        if (version is >1) return routes.SingleOrDefault(x=>x.Kind==kind && x.Version==version && (x.Unit==null || x.Unit==unit));
        if (version==null)
        {
            var active=routes.Where(x=>x.Active && x.Kind==kind && (x.Unit==null || x.Unit==unit))
                .OrderByDescending(x=>x.Unit.HasValue).FirstOrDefault();
            if(active!=null) return active;
        }
        return new(1,kind,null,true,stages);
    }
}
