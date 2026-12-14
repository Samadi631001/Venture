using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.VentureAnalysisAgg;
using RiskManagement.Domain.VentureAnalysisAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class VentureAnalysisService(RiskManagementQueryContext context) : IVentureAnalysisService
{
    public async Task<bool> IsValidAsync(VentureAnalysis item)
    {
        if (item.VentureFkey is null) return false;
        if (item.CreationDate?.Length > 10) return false;
        if (item.VentureFkey != null && !await context.Set<Domain.VentureAgg.Venture>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureFkey)) return false;
        if (item.TblProbabilityFkey != null && !await context.Set<Domain.VentureProbabilityAgg.VentureProbability>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.TblProbabilityFkey)) return false;
        if (item.IntensityFkey != null && !await context.Set<Domain.IntensityAgg.Intensity>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.IntensityFkey)) return false;
        if (item.CompatibilityFkey != null && !await context.Set<Domain.CompatibilityAgg.Compatibility>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.CompatibilityFkey)) return false;
        if (item.ComplexityFkey != null && !await context.Set<Domain.ComplexityAgg.Complexity>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ComplexityFkey)) return false;
        if (item.ImediacyFkey != null && !await context.Set<Domain.ImediacyAgg.Imediacy>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ImediacyFkey)) return false;
        if (item.DuranceFkey != null && !await context.Set<Domain.DuranceAgg.Durance>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.DuranceFkey)) return false;
        if (item.ImpactFkey != null && !await context.Set<Domain.ImpactAgg.Impact>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ImpactFkey)) return false;
        if (item.VenturePeriodFkey != null && !await context.Set<Domain.VenturePeriodAgg.VenturePeriod>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VenturePeriodFkey)) return false;
        if (item.FlwProcessBoxFkey != null && !await context.Set<Domain.FlwProcessBoxAgg.FlwProcessBox>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.FlwProcessBoxFkey)) return false;
        if (item.ProcessDorehHdrFkey != null && !await context.Set<Domain.ProcessDorehHdrAgg.ProcessDorehHdr>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProcessDorehHdrFkey)) return false;
        if (item.AffectDomainId != null && !await context.Set<Domain.AffectDomainAgg.AffectDomain>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.AffectDomainId)) return false;
        if (item.DominoAffectId != null && !await context.Set<Domain.DominoAffectAgg.DominoAffect>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.DominoAffectId)) return false;
        return true;
    }
}
