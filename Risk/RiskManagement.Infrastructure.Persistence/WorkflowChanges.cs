using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.WorkflowAgg;
using RiskManagement.Domain.JobHazardAgg;
using RiskManagement.Domain.JobHazardAnalysisAgg;
using RiskManagement.Domain.JobHazardFactorAgg;
using RiskManagement.Domain.VentureAgg;
using RiskManagement.Domain.VentureAnalysisAgg;
using RiskManagement.Domain.VentureControlAgg;
using RiskManagement.Domain.RiskHeaderAgg;
using RiskManagement.Domain.RiskDetailAgg;
using RiskManagement.Domain.RiskIdentificationAgg;
using RiskManagement.Domain.ControlHeaderAgg;
using RiskManagement.Domain.ControlDetailAgg;
using RiskManagement.Domain.EnvironmentalAssessmentAgg;
using RiskManagement.Domain.EnvironmentalEffectLinkAgg;
using RiskManagement.Domain.EnvironmentalAssessmentDetailAgg;

namespace RiskManagement.Infrastructure.Persistence;

public sealed partial class RiskManagementCommandContext
{
    // Only exact entities loaded here can be written on behalf of the source position.
    private readonly HashSet<object> transitionWrites = new(ReferenceEqualityComparer.Instance);

    internal async Task<bool> PrepareStepAsync(DocumentFlow flow, Workflow step)
    {
        if (CurrentPosition != flow.Assigned || flow.Stage == 4 || step.SenderPositionGuid!=CurrentPosition) return false;
        var owner=flow.Document.Owner;
        var id=flow.Document.Id;
        IPositionRecord? header = flow.Kind switch
        {
            "RiskHeader"=>await RiskHeaders.IgnoreQueryFilters().SingleOrDefaultAsync(x=>x.Guid==flow.Guid),
            "ControlHeader"=>await ControlHeaders.IgnoreQueryFilters().SingleOrDefaultAsync(x=>x.Guid==flow.Guid),
            "EnvironmentalAssessment"=>await EnvironmentalAssessments.IgnoreQueryFilters().SingleOrDefaultAsync(x=>x.Guid==flow.Guid),
            "JobHazard"=>await JobHazards.IgnoreQueryFilters().SingleOrDefaultAsync(x=>x.Guid==flow.Guid),
            "Venture"=>await Ventures.IgnoreQueryFilters().SingleOrDefaultAsync(x=>x.Guid==flow.Guid),
            _=>null
        };
        if(header==null || header.PositionGuid!=owner || header.Revision!=flow.Document.Revision) return false;
        var previous=await Workflows.IgnoreQueryFilters().Where(x=>x.DocumentGuid==flow.Guid && x.DocumentKind==flow.Kind)
            .OrderByDescending(x=>x.Sequence).FirstOrDefaultAsync();
        if ((previous?.Sequence ?? 0)!=flow.Sequence || previous!=null && previous.ReceiverPositionGuid!=CurrentPosition) return false;

        if (step.TargetPeriodId is int period)
        {
            if (step.Decision!="monitor" || !flow.Document.Periods.Any(p=>p.Id==period)) return false;
            if (header is JobHazard hazard)
            {
                var rows=JobHazardAnalyses.IgnoreQueryFilters().Where(x=>x.PositionGuid==owner && x.JobHazardId==id);
                if(await rows.AnyAsync(x=>x.JobHazardPeriodId==period)) return false;
                var source=await rows.Where(x=>x.JobHazardPeriodId==hazard.JobHazardPeriodId).ToListAsync();
                if(source.Count==0) return false;
                foreach(var row in source)
                {
                    var copy=new JobHazardAnalysis(position!.UserGuid,owner)
                    {
                        JobHazardId=id, JobHazardPeriodId=period, CreationDate=step.Date,
                        IntensityId=row.IntensityId, VentureProbabilityId=row.VentureProbabilityId, SendType=0
                    };
                    JobHazardAnalyses.Add(copy);
                    transitionWrites.Add(copy);
                }
                hazard.JobHazardPeriodId=period;
            }
            else if(header is Venture venture)
            {
                var rows=VentureAnalyses.IgnoreQueryFilters().Where(x=>x.PositionGuid==owner && x.VentureId==id);
                if(await rows.AnyAsync(x=>x.VenturePeriodId==period)) return false;
                var source=await rows.Where(x=>x.VenturePeriodId==venture.PeriodId).ToListAsync();
                if(source.Count==0) return false;
                foreach(var row in source)
                {
                    var copy=new VentureAnalysis(position!.UserGuid,owner);
                    copy.Edit(position.UserGuid,row);
                    copy.VenturePeriodId=period;
                    copy.CreationDate=step.Date;
                    copy.SendType=0;
                    VentureAnalyses.Add(copy);
                    transitionWrites.Add(copy);
                }
                venture.PeriodId=period;
            }
            else return false;
        }
        if(previous is { IsRead: not true })
        {
            previous.IsRead=true;
            previous.ReceivedDate=step.Date;
            previous.ReceivedTime=step.Time;
            previous.Revision++;
            transitionWrites.Add(previous);
        }
        header.Revision++;
        transitionWrites.Add(header);
        return true;
    }

    private void GuardWorkflowEdits()
    {
        var changes=ChangeTracker.Entries().Where(e=>e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Where(e=>!transitionWrites.Contains(e.Entity)).ToArray();
        var parents=new HashSet<(string Kind,int Id)>();
        foreach(var e in changes)
        {
            if (e.Entity is not IPositionRecord) continue;
            if (e.Entity is EnvironmentalEffectLink)
            {
                foreach(var fields in new[]{e.CurrentValues,e.OriginalValues})
                    if(fields["EnvironmentalAssessmentDetailId"] is int detail &&
                        EnvironmentalAssessmentDetails.Where(x=>x.Id==detail).Select(x=>x.EnvironmentalAssessmentId).SingleOrDefault() is int parent)
                        parents.Add(("EnvironmentalAssessment",parent));
            }
            string? kind=e.Metadata.ClrType.Name;
            if (DocumentFlow.Supported(kind) && e.State!=EntityState.Added)
            {
                var id=(int)e.Property("Id").CurrentValue!;
                if(e.State==EntityState.Deleted && Workflows.IgnoreQueryFilters().Any(w=>w.DocumentKind==kind && w.MasterId==id))
                    throw new WorkflowLockedException("سند دارای سابقه گردش قابل حذف نیست.");
                parents.Add((kind,id));
            }
            foreach(var values in new[]{e.OriginalValues,e.CurrentValues})
            {
                void Link(string name,string field)
                {
                    if(values[field] is int id) parents.Add((name,id));
                }
                switch(e.Entity)
                {
                    case RiskDetail or RiskIdentification: Link("RiskHeader","RiskHeaderId"); break;
                    case ControlDetail: Link("ControlHeader","ControlHeaderId"); break;
                    case JobHazardFactor or JobHazardAnalysis: Link("JobHazard","JobHazardId"); break;
                    case VentureAnalysis: Link("Venture","VentureId"); break;
                    case EnvironmentalAssessmentDetail: Link("EnvironmentalAssessment","EnvironmentalAssessmentId"); break;
                    case VentureControl:
                        Link("JobHazard","JobHazardId");
                        Link("Venture","VentureId");
                        if(values["EnvironmentalAssessmentDetailId"] is int detail &&
                            EnvironmentalAssessmentDetails.Where(x=>x.Id==detail).Select(x=>x.EnvironmentalAssessmentId).SingleOrDefault() is int parent)
                            parents.Add(("EnvironmentalAssessment",parent));
                        break;
                }
            }
        }
        foreach(var (kind,id) in parents)
        {
            var stage=Workflows.IgnoreQueryFilters().Where(x=>x.DocumentKind==kind && x.MasterId==id)
                .OrderByDescending(x=>x.Sequence).Select(x=>x.Stage).FirstOrDefault();
            if(stage is not (null or 1)) throw new WorkflowLockedException("ویرایش سند فقط در مرحله ثبت امکان دارد.");
        }
    }
}
