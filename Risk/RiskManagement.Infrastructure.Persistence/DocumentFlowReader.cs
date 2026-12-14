using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.WorkflowAgg;
using RiskManagement.Domain.RiskHeaderAgg;
using RiskManagement.Domain.RiskDetailAgg;
using RiskManagement.Domain.RiskGradeAgg;
using RiskManagement.Domain.RiskIdentificationAgg;
using RiskManagement.Domain.RiskSeverityAgg;
using RiskManagement.Domain.ControlHeaderAgg;
using RiskManagement.Domain.ControlDetailAgg;
using RiskManagement.Domain.VentureAgg;
using RiskManagement.Domain.VentureAnalysisAgg;
using RiskManagement.Domain.VenturePeriodAgg;
using RiskManagement.Domain.VentureControlAgg;
using RiskManagement.Domain.JobHazardAgg;
using RiskManagement.Domain.JobHazardPeriodAgg;
using RiskManagement.Domain.JobHazardAnalysisAgg;
using RiskManagement.Domain.JobHazardFactorAgg;
using RiskManagement.Domain.EnvironmentalAssessmentAgg;
using RiskManagement.Domain.EnvironmentalAssessmentDetailAgg;

namespace RiskManagement.Infrastructure.Persistence;

public static class DocumentFlowReader
{
    public static async Task<DocumentFlow?> Load(DbContext db, IPositionContext current, WorkflowRoutes routes, string kind, Guid guid)
    {
        if (!DocumentFlow.Supported(kind) || guid == Guid.Empty || !await current.IsGrantedAsync([kind+".Read"])) return null;
        var actor = current.PositionGuid;
        var history = await db.Set<Workflow>().IgnoreQueryFilters()
            .Where(x => x.DocumentKind == kind && x.DocumentGuid == guid)
            .OrderBy(x => x.Sequence).Select(x => new FlowEntry(x.Sequence!.Value,x.Stage!.Value,x.Decision!,
                x.SenderPositionGuid,x.ReceiverPositionGuid,x.Date,x.Time,x.Comment,x.TargetPeriodId,x.ProcessVersion ?? 1)).ToArrayAsync();
        // Only the owner and the current assignee may read this document projection.
        var owner = history.FirstOrDefault()?.Sender ?? actor;
        if (actor == Guid.Empty || actor != owner && actor != history.LastOrDefault()?.Receiver) return null;
        IQueryable<T> Rows<T>() where T:class,IPositionRecord =>
            db.Set<T>().AsNoTracking().IgnoreQueryFilters().Where(x=>x.PositionGuid==owner);
        FlowDocument document;
        switch(kind)
        {
            case "RiskHeader":
            {
                var h=await Rows<RiskHeader>().SingleOrDefaultAsync(x=>x.Guid==guid);
                if(h==null) return null;
                var lines=Rows<RiskDetail>().Where(x=>x.RiskHeaderId==h.Id);
                var text=await lines.Select(x=>x.Description ?? "عامل ریسک").ToArrayAsync();
                var grades=Rows<RiskGrade>();
                var severities=Rows<RiskSeverity>();
                var identities=Rows<RiskIdentification>();
                var missing=await lines.AnyAsync(x=>x.ProbabilityId!=null && x.ConsequenceId!=null &&
                    grades.Any(g=>g.ProbabilityId==x.ProbabilityId && g.ConsequenceId==x.ConsequenceId &&
                        severities.Any(s=>s.Id==g.RiskSeverityId && s.IsFormIdentity==true)) &&
                    !identities.Any(i=>i.RiskHeaderId==h.Id && i.RiskDetailId==x.Id));
                document=new(h.Id,owner,h.Revision,h.UnitGuid,$"ثبت ریسک {h.Number} · {h.Date}",text,
                    text.Length==0?"حداقل یک عامل ریسک وارد کنید.":missing?"شناسنامه عوامل مشمول را تکمیل کنید.":null,[]);
                break;
            }
            case "ControlHeader":
            {
                var h=await Rows<ControlHeader>().SingleOrDefaultAsync(x=>x.Guid==guid);
                if(h==null) return null;
                var text=await Rows<ControlDetail>().Where(x=>x.ControlHeaderId==h.Id)
                    .Select(x=>x.Description ?? "فعالیت").ToArrayAsync();
                var unit=await Rows<RiskHeader>().Where(x=>x.Id==h.RiskHeaderId).Select(x=>x.UnitGuid).SingleOrDefaultAsync();
                document=new(h.Id,owner,h.Revision,unit,$"اقدامات کنترلی {h.Number} · {h.Date}",text,
                    text.Length==0?"ابتدا فعالیت‌ها را ثبت کنید.":null,[]);
                break;
            }
            case "EnvironmentalAssessment":
            {
                var h=await Rows<EnvironmentalAssessment>().SingleOrDefaultAsync(x=>x.Guid==guid);
                if(h==null) return null;
                var lines=await Rows<EnvironmentalAssessmentDetail>().Where(x=>x.EnvironmentalAssessmentId==h.Id)
                    .Select(x=>new{x.Id,x.DangerType,x.Actions}).ToArrayAsync();
                var ids=lines.Select(x=>x.Id).ToArray();
                var controls=await Rows<VentureControl>().Where(c=>ids.Contains(c.EnvironmentalAssessmentDetailId ?? -1))
                    .Select(c=>new{c.EnvironmentalAssessmentDetailId,c.Description}).ToArrayAsync();
                var missing=lines.Any(x=>!controls.Any(c=>c.EnvironmentalAssessmentDetailId==x.Id));
                var text=lines.Select(x=>$"جنبه {x.Id} · {x.DangerType} · {x.Actions} · "+string.Join("، ",
                    controls.Where(c=>c.EnvironmentalAssessmentDetailId==x.Id).Select(c=>c.Description))).ToArray();
                document=new(h.Id,owner,h.Revision,h.UnitGuid,$"جنبه‌ها و آثار {h.FormNumber} · {h.Year}",text,
                    lines.Length==0?"جنبه‌ها و آثار را ثبت کنید.":missing?"برای هر ردیف اقدام کنترلی ثبت کنید.":null,[]);
                break;
            }
            case "JobHazard":
            {
                var h=await Rows<JobHazard>().SingleOrDefaultAsync(x=>x.Guid==guid);
                if(h==null) return null;
                var factors=await Rows<JobHazardFactor>().Where(x=>x.JobHazardId==h.Id).Select(x=>x.Title ?? "عامل").ToArrayAsync();
                var controls=await Rows<VentureControl>().Where(x=>x.JobHazardId==h.Id).Select(x=>x.Description ?? "اقدام").ToArrayAsync();
                var periods=await Rows<JobHazardPeriod>().Where(x=>x.Id!=h.JobHazardPeriodId && x.ClosePeriod!=true)
                    .Select(x=>new FlowPeriod(x.Id,x.PeriodDescription ?? x.Id.ToString())).ToArrayAsync();
                document=new(h.Id,owner,h.Revision,h.UnitGuid,$"مخاطره {h.FormNumber} · {h.Title}",[..factors,..controls],
                    controls.Length==0?"اقدامات کنترلی مخاطره را ثبت کنید.":null,periods);
                break;
            }
            case "Venture":
            {
                var h=await Rows<Venture>().SingleOrDefaultAsync(x=>x.Guid==guid);
                if(h==null) return null;
                var analyses=await Rows<VentureAnalysis>().Where(x=>x.VentureId==h.Id && x.VenturePeriodId==h.PeriodId)
                    .Select(x=>x.CreationDate ?? "تحلیل").ToArrayAsync();
                var controls=await Rows<VentureControl>().Where(x=>x.VentureId==h.Id).Select(x=>x.Description ?? "اقدام").ToArrayAsync();
                var periods=await Rows<VenturePeriod>().Where(x=>x.Id!=h.PeriodId && x.ClosePeriod!=true)
                    .Select(x=>new FlowPeriod(x.Id,x.PeriodDescription ?? x.Id.ToString())).ToArrayAsync();
                document=new(h.Id,owner,h.Revision,h.UnitGuid,$"ریسک سازمانی {h.FormNumber} · {h.Description}",[..analyses,..controls],
                    analyses.Length==0?"پارامترهای تحلیل دوره را وارد کنید.":controls.Length==0?"اقدام کنترلی ثبت کنید.":null,periods);
                break;
            }
            default: return null;
        }
        var route=routes.Resolve(kind,document.Unit,history.FirstOrDefault()?.Version);
        if (route==null || history.Any(x=>x.Version!=route.Version)) return null;
        int? startAfter=null;
        if(kind=="Venture" && history.Length==0)
        {
            var liaison=await current.IsGrantedAsync(["Workflow.StartAsLiaison"]);
            var secretary=await current.IsGrantedAsync(["Workflow.StartAsSecretary"]);
            if(liaison!=secretary) startAfter=liaison?5:6;
        }
        return new(kind,guid,document,history,route,startAfter);
    }
}
