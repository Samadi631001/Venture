using RiskManagement.Domain.VentureAgg;
using RiskManagement.Domain.VentureProbabilityAgg;
using RiskManagement.Domain.IntensityAgg;
using RiskManagement.Domain.CompatibilityAgg;
using RiskManagement.Domain.ComplexityAgg;
using RiskManagement.Domain.UrgencyAgg;
using RiskManagement.Domain.DurationAgg;
using RiskManagement.Domain.ImpactAgg;
using RiskManagement.Domain.VenturePeriodAgg;
using RiskManagement.Domain.ProcessStepAgg;
using RiskManagement.Domain.ProcessPeriodAgg;
using RiskManagement.Domain.ImpactScopeAgg;
using RiskManagement.Domain.DominoEffectAgg;
namespace RiskManagement.Domain.VentureAnalysisAgg.Service;

public class VentureAnalysisService(IVentureRepository ventureRepository, IVentureProbabilityRepository ventureProbabilityRepository, IIntensityRepository intensityRepository, ICompatibilityRepository compatibilityRepository, IComplexityRepository complexityRepository, IUrgencyRepository urgencyRepository, IDurationRepository durationRepository, IImpactRepository impactRepository, IVenturePeriodRepository venturePeriodRepository, IProcessStepRepository processStepRepository, IProcessPeriodRepository processPeriodRepository, IImpactScopeRepository impactScopeRepository, IDominoEffectRepository dominoEffectRepository) : IVentureAnalysisService
{
    public async Task<bool> IsValidAsync(VentureAnalysis item)
    {
        if (item.VentureId is null) return false;
        if (item.CreationDate?.Length > 10) return false;
        if (item.VentureId != null && !await ventureRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureId)) return false;
        if (item.VentureProbabilityId != null && !await ventureProbabilityRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureProbabilityId)) return false;
        if (item.IntensityId != null && !await intensityRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.IntensityId)) return false;
        if (item.CompatibilityId != null && !await compatibilityRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.CompatibilityId)) return false;
        if (item.ComplexityId != null && !await complexityRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ComplexityId)) return false;
        if (item.UrgencyId != null && !await urgencyRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.UrgencyId)) return false;
        if (item.DurationId != null && !await durationRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.DurationId)) return false;
        if (item.ImpactId != null && !await impactRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ImpactId)) return false;
        if (item.VenturePeriodId != null && !await venturePeriodRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VenturePeriodId)) return false;
        if (item.ProcessStepId != null && !await processStepRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProcessStepId)) return false;
        if (item.ProcessPeriodId != null && !await processPeriodRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProcessPeriodId)) return false;
        if (item.ImpactScopeId != null && !await impactScopeRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ImpactScopeId)) return false;
        if (item.DominoEffectId != null && !await dominoEffectRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.DominoEffectId)) return false;
        return true;
    }
}
